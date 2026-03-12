using AutoScrewDriver.Events;
using AutoScrewDriver.Helper;
using AutoScrewDriver.Models;
using NLog;
namespace AutoScrewDriver.Services
{
    public class WorkController
    {
        private readonly object _plcLock = new ();
        private readonly ModbusTcp _modbus;
        public string Address => $"{_modbus._ip}:{_modbus._port}";
        private PlcDataModel PlcData => App.PlcData;
        private readonly Timer _timerRead;
        private readonly Timer _timerSave;
        private int _readErrorCount = 0;
        private Queue<AlarmLog> _alarmsQueue = new();
        private readonly object _alarmsQueueLock = new();
        private ushort _lastAlarmCode = 0;
        private DateOnly _lastSaveProductionDate;
        public WorkController(ModbusTcp modbus)
        {
            _modbus = modbus;
            if (_modbus.IsConnected)
            {
                _timerRead = new Timer(async _ =>
                {
                    try
                    {
                        await ReadPlcData();
                    }
                    catch (Exception ex)
                    {
                        GlobalEvents.OnEvent(this, new EventHandlerArgs("读取PLC数据错误" + ex.Message, true, false));
                    }
                }, null, 0, 100);
                _timerSave = new Timer(async _ =>
                {
                    try
                    {
                        await SaveAlarmLogToDatabase();
                    }
                    catch (Exception ex)
                    {
                        GlobalEvents.OnEvent(this, new EventHandlerArgs("保存报警记录到数据库错误" + ex.Message, true, false));
                    }
                }, null, 0, 20000);
            }
        }


        public async Task<bool> Connect(string ip, int port)
        {
            _modbus._ip = ip;
            _modbus._port = port;
            return await _modbus.Connect();
        }

        public async Task Start()
        {
            try
            {
                await _modbus.WriteSingleRegister((byte)1, 101, 1);
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this,new EventHandlerArgs("错误"+ex.Message));
            }
        }

        public async Task Stop()
        {
            try
            {
                await _modbus.WriteSingleRegister(1, 101, 0);
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs (ex.Message));
            }
        }

        public async Task ChangeManualMode()
        {
            if (PlcData.DeviceStatus == 1)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs("请先停止自动运行",true,true,false));
                return;
            }
            else if(PlcData.AllowRunning == 0)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs("当前不允许运行", true, true, false));
                return;
            }
            try
            {
                await _modbus.WriteSingleRegister(1, 104, 0);
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs(ex.Message));
            }
        }

        public async Task ChangeAutoMode()
        {
            try
            {
                await _modbus.WriteSingleRegister(1, 104, 1);
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs(ex.Message));
            }
        }

        // 读Plc
        private async Task ReadPlcData()
        {
            if (!_modbus.IsConnected) return;
            try
            {
                var res = await _modbus.ReadHoldingRegisters(1,0,38);
                lock (_plcLock)
                {
                    // 设备状态
                    App.PlcData.DeviceStatus = res[0];
                    App.PlcData.AllowRunning = res[1];
                    App.PlcData.WorkMode = res[9];
                    // 工位状态
                    App.PlcData.FixtureStatus = res[4];
                    App.PlcData.ScrewdriverStatus = res[8];
                    App.PlcData.ScrewResult = res[12];

                    // 产量
                    App.PlcData.TodayProduction = (int)((res[21] << 16) | res[20]);
                    App.PlcData.TotalProduction = (int)((res[23] << 16) | res[22]);
                    App.PlcData.GoodProduction = (int)((res[25] << 16 )| res[24]);
                    App.PlcData.YieldRate = Math.Round((double)App.PlcData.GoodProduction / (double)App.PlcData.TotalProduction * 100, 1);
                    App.PlcData.BadProduction = (int)((res[27] << 16) | res[26]);
                    App.PlcData.BadRate = Math.Round((double)App.PlcData.BadProduction / (double)App.PlcData.TotalProduction * 100, 1);

                    // 实时数据
                    App.PlcData.Torque = (double)res[10] / 100.00;
                    App.PlcData.Depth = (double)res[11] / 100.00;
                    App.PlcData.DepthRate = res[14];
                    // 报警数据
                    if (res[30] != 0 && _lastAlarmCode != res[30])
                    {
                        
                        _lastAlarmCode = res[30];
                        AlarmLog alarm = new()
                        {
                            CreateTime = DateTime.Now,
                            Status = "未处理",
                            AlarmMsg = res[30] switch
                            {
                                1 => "急停",
                                2 => "夹具故障",
                                3 => "电批故障",
                                4 => "扭力超限",
                                5 => "深度超限",
                                6 => "无产品报警",
                                7 => "锁付超时",
                                _ => "未知报警"
                            }
                        };
                        lock (_alarmsQueueLock)
                        {
                            _alarmsQueue.Enqueue(alarm);
                        }
                        GlobalEvents.OnEvent(this, new EventHandlerArgs("发生报警：" + alarm.AlarmMsg));
                    }
                }
                var today = DateOnly.FromDateTime(DateTime.Now);
                if (_lastSaveProductionDate != today)
                {
                    _lastSaveProductionDate = today;
                    _ = Task.Run(async () => await SaveProdution());
                }
            }
            catch (Exception ex)
            {
                if(_readErrorCount < 5)
                {
                    GlobalEvents.OnEvent(this, new EventHandlerArgs("读取PLC错误"+ex.Message,true,false));
                    _readErrorCount++;
                }
                else if(_readErrorCount == 5) 
                {
                    GlobalEvents.OnEvent(this, new EventHandlerArgs("读取PLC错误,请检查连接" + ex.Message));
                    _modbus.Close();
                }
                
            }
            
        }

        // 保存报警记录到数据库
        private async Task SaveAlarmLogToDatabase()
        {
            try
            {
                if (_alarmsQueue != null && _alarmsQueue.Count > 0)
                {

                    List<AlarmLog> alarmsToSave = [];
                    Queue<AlarmLog> tempQueue = null;
                    lock (_alarmsQueueLock)
                    {
                        tempQueue = _alarmsQueue;
                        _alarmsQueue = new();
                    }
                    alarmsToSave.AddRange(tempQueue);
                    int res = await DbService.AddAlarms(alarmsToSave);
                    if (res == 0)
                    {
                        GlobalEvents.OnEvent(this, new EventHandlerArgs("保存报警记录到数据库失败", true, false));
                    }
                }
            }
            catch(Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs("保存报警记录到数据库错误" + ex.Message,true,false));
            }
        }

        // 保存产量记录到数据库
        public static async Task<int> SaveProdution()
        {
            var productlog = new ProductLog
            {
                Date = DateTime.Today ,
                Production = App.PlcData.TodayProduction,
                GoodProduction = App.PlcData.GoodProduction,
                BadProduction = App.PlcData.BadProduction
            };
            int res = 0;
            try
            {
                res = await DbService.AddProduct(productlog);
                if(res == 0)
                {
                    GlobalEvents.OnEvent(null, new EventHandlerArgs("保存产量记录到数据库错误,数据" + productlog.ToString(), true, false));
                }
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(null, new EventHandlerArgs("保存产量记录到数据库错误" + ex.Message + "数据" + productlog.ToString(), true, false));
            }
            return res;
        }

    }
}
