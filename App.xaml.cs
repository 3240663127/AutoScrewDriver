using AutoScrewDriver.Models;
using AutoScrewDriver.Services;
using AutoScrewDriver.ViewModels;
using AutoScrewDriver.Views;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using NLog;
using SkiaSharp;
using System;
using System.IO;
using System.Reflection;
using System.Windows;

using System.Windows;

namespace AutoScrewDriver
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static WorkController WorkController { get; private set; }
        public static PlcDataModel PlcData { get; } = new PlcDataModel();
        public static AlarmLog alarmLog { get; } = new AlarmLog();
        public static readonly ILogger Logger = LogManager.GetCurrentClassLogger();
        public static ModbusTcp GlobalModbus = new ModbusTcp();
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var logger = NLog.LogManager.Setup().LoadConfigurationFromFile().GetCurrentClassLogger();
            logger.Debug("应用程序启动");
            // 创建全局实例
            GlobalModbus.Connect().ContinueWith(connectTask =>
            {
                if (connectTask.Result)
                {
                    Logger.Info("Modbus TCP connection established successfully.");
                }
                else
                {
                    Logger.Error("Failed to establish Modbus TCP connection.");
                }
            });

            WorkController = new WorkController(GlobalModbus);

            
        }
    }

}
