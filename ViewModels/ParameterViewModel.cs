using AutoScrewDriver.Events;
using AutoScrewDriver.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoScrewDriver.Models;

namespace AutoScrewDriver.ViewModels
{
    public partial class ParameterViewModel : ObservableObject
    {
        private ModbusTcp _modbus;
        public ParameterViewModel(ModbusTcp modbus)
        {
            _modbus = modbus;
            Task.Run(()=>ReadParam());
        }
        [ObservableProperty]
        private string _targetTorque;
        [ObservableProperty]
        private string _maxTorque;
        [ObservableProperty]
        private string _minTorque;
        [ObservableProperty]
        private string _targetDepth;
        [ObservableProperty]
        private string _maxDepth;
        [ObservableProperty]
        private string _minDepth;
        [ObservableProperty]
        private string _screwLockSpeed;
        [ObservableProperty]
        private string _screwDropSpeed;
        [ObservableProperty]
        private string _screwUpSpeed;
        [ObservableProperty]
        private string _screwLockTimeout;

        [RelayCommand]
        private async void ReadParam()
        {
            try
            {
                if (!_modbus.IsConnected) return;
                await _modbus.ReadHoldingRegisters(1, 200, 10).ContinueWith(t =>
                {
                    if (t.IsCompletedSuccessfully)
                    {
                        var res = t.Result;
                        TargetTorque = res[0].ToString();
                        MaxTorque = res[1].ToString();
                        MinTorque = res[2].ToString();
                        TargetDepth = res[3].ToString();
                        MaxDepth = res[4].ToString();
                        MinDepth = res[5].ToString();
                        ScrewLockSpeed = res[6].ToString();
                        ScrewDropSpeed = res[7].ToString();
                        ScrewUpSpeed = res[8].ToString();
                        ScrewLockTimeout = res[9].ToString();
                    }
                });
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs(ex.Message));
            }
        }

        [RelayCommand]
        private async void SaveParam()
        {
            try
            {
                int count = await DbService.UpdateParam(new ParamModel
                {
                    TargetTorque = ushort.Parse(TargetTorque),
                    MaxTorque = ushort.Parse(MaxTorque),
                    MinTorque = ushort.Parse(MinTorque),
                    TargetDepth = ushort.Parse(TargetDepth),
                    MaxDepth = ushort.Parse(MaxDepth),
                    MinDepth = ushort.Parse(MinDepth),
                    ScrewLockSpeed = ushort.Parse(ScrewLockSpeed),
                    ScrewDropSpeed = ushort.Parse(ScrewDropSpeed),
                    ScrewUpSpeed = ushort.Parse(ScrewUpSpeed),
                    ScrewLockTimeout = ushort.Parse(ScrewLockTimeout)
                });
                if(count > 0)
                {
                    GlobalEvents.OnEvent(this, new EventHandlerArgs("保存参数成功",false,true));
                }
                else
                {
                    GlobalEvents.OnEvent(this, new EventHandlerArgs("保存参数失败"));
                }
                
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs(ex.Message));
            }
        }
        [RelayCommand]
        private async void ImportParam()
        {
            try
            {
                var param = await DbService.GetParam();
                List<ushort> d = [];
                TargetTorque = param.TargetTorque.ToString();
                MaxTorque = param.MaxTorque.ToString();
                MinTorque = param.MinTorque.ToString();
                TargetDepth = param.TargetDepth.ToString();
                MaxDepth = param.MaxDepth.ToString();
                MinDepth = param.MinDepth.ToString();
                ScrewLockSpeed = param.ScrewLockSpeed.ToString();
                ScrewDropSpeed = param.ScrewDropSpeed.ToString();
                ScrewUpSpeed = param.ScrewUpSpeed.ToString();
                ScrewLockTimeout = param.ScrewLockTimeout.ToString();
                d.Add(param.TargetTorque);
                d.Add(param.MaxTorque);
                d.Add(param.MinTorque);
                d.Add(param.TargetDepth);
                d.Add(param.MaxDepth);
                d.Add(param.MinDepth);
                d.Add(param.ScrewLockSpeed);
                d.Add(param.ScrewDropSpeed);
                d.Add(param.ScrewUpSpeed);
                d.Add(param.ScrewLockTimeout);
                await _modbus.WriteMultipleRegisters(1, 200, [.. d]);
                GlobalEvents.OnEvent(this, new EventHandlerArgs("导入参数成功，已写入PLC", false, true));
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs(ex.Message));
            }
        }
    }
}
