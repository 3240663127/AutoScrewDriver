using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Sockets;
using System.Text;
using NModbus;
using AutoScrewDriver.Models;
using AutoScrewDriver.Events;
using AutoScrewDriver.Lock;

namespace AutoScrewDriver.Services
{
    public class ModbusTcp
    {
        public string _ip = "127.0.0.1";
        public int _port = 502;
        private TcpClient _tcp = new();
        private IModbusMaster _modbus;   
        private int _connectCount = 0;
        public bool IsConnected => _tcp.Connected;
        public async Task<bool> Connect()
        {
            try
            {
                _tcp.Close();
                _tcp = new TcpClient();
                await _tcp.ConnectAsync(_ip, _port);
                GlobalTcpData.Ip = _ip;
                GlobalTcpData.Port = _port.ToString();
                var factory = new ModbusFactory();
                _modbus = factory.CreateMaster(_tcp);
                return true;
            }
            catch (Exception ex)
            {
                if (_connectCount <= 3)
                {
                    GlobalEvents.OnEvent(this, new EventHandlerArgs(ex.Message));
                    _connectCount++;
                }
                return false;
            }
        }

        public async void Close()
        {
            _tcp.Close();
            _tcp.Dispose();
            _modbus.Dispose();
        }

        public async Task<ushort[]> ReadHoldingRegisters(byte slaveId, ushort startAddress, ushort numberOfPoints)
        {
            if (_modbus == null)
            {
                bool connected = await Connect();
                if (!connected)
                {
                    GlobalEvents.OnEvent(this, new EventHandlerArgs("未连接"));
                }
            }
            try
            {

                return await _modbus.ReadHoldingRegistersAsync(slaveId, startAddress, numberOfPoints);
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs (ex.Message));
                return null;
            }
        }

        public async Task WriteSingleRegister(byte slaveId, ushort registerAddress, ushort value)
        {
            if (_modbus == null)
            {
                bool connected = await Connect();
                if (!connected)
                {
                    GlobalEvents.OnEvent(this,new EventHandlerArgs("未连接"));
                }
            }
            try
            {
                await _modbus.WriteSingleRegisterAsync(slaveId, registerAddress, value);
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs ("错误" + ex.Message));
            }
        }

        public async Task WriteMultipleRegisters(byte slaveId, ushort startAddress, ushort[] data)
        {
            if (_modbus == null)
            {
                bool connected = await Connect();
                if (!connected)
                {
                    GlobalEvents.OnEvent(this, new EventHandlerArgs("未连接"));
                }
            }
            try
            {
                await _modbus.WriteMultipleRegistersAsync(slaveId, startAddress, data);
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs (ex.Message));
            }
        }
    }
}
