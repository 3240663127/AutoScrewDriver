using AutoScrewDriver.Events;
using AutoScrewDriver.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace AutoScrewDriver.Services
{
    public class ManualControlService
    {
        private readonly ModbusTcp _modbus;
        public ManualControlService(ModbusTcp modbus)
        {
            _modbus = modbus;
        }

        private bool CheckConnect()
        {
            if(_modbus == null || _modbus.IsConnected == false)return false;  
            return true;
        }

        public async Task Start()
        {
            if (!CheckConnect()) return;
            if (App.PlcData.DeviceStatus == 1)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs("请先停止自动运行"));
                return;
            }
            else if (App.PlcData.AllowRunning == 0)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs("当前不允许运行"));
                return;
            }
            else if(App.PlcData.WorkMode == 1)
            {
                await _modbus.WriteSingleRegister((byte)1, 104, 0);
            }
            await _modbus.WriteSingleRegister((byte)1, 100, 1);
        }

        public async Task Pause()
        {
            if (!CheckConnect()) return;
            await _modbus.WriteSingleRegister((byte)1, 101, 1);
        }

        public async Task Stop()
        {
            if (!CheckConnect()) return;
            await _modbus.WriteSingleRegister((byte)1, 105, 1);
        }

        public async Task StopReset()
        {
            if (!CheckConnect()) return;
            await _modbus.WriteSingleRegister((byte)1, 103, 1);
        }

        public async Task OpFixture(int op) // op: 1-夹紧 0-松开
        {
            if (!CheckConnect()) return;
            await _modbus.WriteSingleRegister((byte)1, 110, (ushort)op);
        }

        

    }
}
