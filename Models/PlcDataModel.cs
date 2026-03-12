using AutoScrewDriver.Events;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Drawing.Drawing2D;
using System.Xml.Linq;

namespace AutoScrewDriver.Models
{
    public partial class PlcDataModel:ObservableObject
    {

        // 总体状态
        [ObservableProperty]
        private ushort _deviceStatus; // 自动运行状态
        partial void OnDeviceStatusChanged(ushort value)
        {
            OnPropertyChanged(nameof(DeviceStatusText));
            OnPropertyChanged(nameof(DeviceStatusButtonIcon));
            OnPropertyChanged(nameof(DeviceStatusButtonColor));
            OnPropertyChanged(nameof(DeviceStatusTextColor));
            OnPropertyChanged(nameof(ManualTipsText));
            OnPropertyChanged(nameof(FaultStatus));
            OnPropertyChanged(nameof(FaultStatusColor));

        }
        public string DeviceStatusText => DeviceStatus switch
        {
            0 => "待机",
            1 => "自动运行",
            2 => "手动",
            3 => "暂停",
            4 => "故障",
            5 => "急停",
            _ => "未知"
        };
        public string DeviceStatusButtonIcon => DeviceStatus == 1 ? "⏸️" : "▶️";
        public string DeviceStatusButtonColor => DeviceStatus == 1 ? "#27AE60" : "#E74C3C";

        public string DeviceStatusTextColor => DeviceStatus switch
        {
            0 => "#3498DB",
            1 => "#2ECC71",
            2 => "#FFD6BA00",
            3 => "#F39C12",
            4 => "#E74C3C",
            5 => "#E74C3C",
            _ => "#95A5A6"
        };

        [ObservableProperty]
        private ushort _workMode;
        partial void OnWorkModeChanged(ushort value)
        {
            OnPropertyChanged(nameof(WorkModeText));
            OnPropertyChanged(nameof(WorkModeTextColor));
            OnPropertyChanged(nameof(ManualTipsText));
            OnPropertyChanged(nameof(ManualTipsIcon));
            OnPropertyChanged(nameof(ManualTipsIconColor));
        }
        public string WorkModeText => WorkMode == 0 ? "手动" : "自动";
        public string WorkModeTextColor => WorkMode == 0 ? "#FFD6BA00" : "#3498DB";
        public string ManualTipsText => WorkMode == 0 && DeviceStatus == 2 ? "当前处于手动模式，请谨慎操作(已启动)" : WorkMode == 0 && DeviceStatus == 0 ? "点击启动开始控制" :"切换到手动模式，进行调试或维修";
        public string ManualTipsIcon => WorkMode == 0 ? "⚠️" : "ℹ️";
        public string ManualTipsIconColor => WorkMode == 0 ? "#F39C12" : "#FF787878";

        public ushort AllowRunning;

        public string FaultStatus => DeviceStatus switch
        {
            4 => "故障",
            5 => "急停",
            _ => "正常"
        };
        public string FaultStatusColor => DeviceStatus switch
        {
            4 => "#E74C3C",
            5 => "#E74C3C",
            _ => "#27AE60"
        };

        // 产量
        [ObservableProperty]
        private int _todayProduction; // 今日产量
        [ObservableProperty]
        private int _totalProduction;
        [ObservableProperty]
        private int _goodProduction;
        [ObservableProperty]
        private int _badProduction;
        [ObservableProperty]
        private double _yieldRate; // 良率
        [ObservableProperty]
        private double _badRate; // 不良率

        // 实时锁付结果
        [ObservableProperty]
        private double _torque; // 扭力
        [ObservableProperty]
        private double _depth; // 深度
        [ObservableProperty]
        private ushort _depthRate;
        

        // 工位状态
        [ObservableProperty]
        private ushort _fixtureStatus; // 夹具状态
        partial void OnFixtureStatusChanged(ushort value)
        {
            OnPropertyChanged(nameof(FixtureStatusText));
            OnPropertyChanged(nameof(FixtureStatusColor));
            OnPropertyChanged(nameof(FixtureStatusIcon));
            OnPropertyChanged(nameof(ManualFixtureStatus));
        }
        public string ManualFixtureStatus => FixtureStatus switch
        {
            0 => "OFF",
            1 => "ON",
            _ => "??"
        };
        public string FixtureStatusText => FixtureStatus switch
        {
            0 => "松开",
            1 => "夹紧",
            _ => "未知"
        };
        public string FixtureStatusIcon => FixtureStatus switch
        {
            0 => "🔓",
            1 => "🔒",
            _ => "??"
        };
        public string FixtureStatusColor => FixtureStatus switch
        {
            0 => "#E74C3C",
            1 => "#27AE60",
            _ => "#95A5A6"
        };
        [ObservableProperty]
        private ushort _screwdriverStatus; // 电批状态
        partial void OnScrewdriverStatusChanged(ushort value)
        {
            OnPropertyChanged(nameof(ScrewdriverStatusText));
            OnPropertyChanged(nameof(ScrewdriverStatusColor));
            OnPropertyChanged(nameof(ScrewdriverTopStatus));
            OnPropertyChanged(nameof(ScrewdriverTopStatusColor));
            OnPropertyChanged(nameof(ScrewdriverBottomStatus));
            OnPropertyChanged(nameof(ScrewdriverBottomStatusColor));
        }
        public string ScrewdriverStatusText => ScrewdriverStatus switch
        {
            0 => "上限位",
            1 => "下降中",
            2 => "上升中",
            3 => "下限位",
            _ => "未知"
        };
        public string ScrewdriverStatusColor => ScrewdriverStatus switch
        {
            0 => "#E74C3C",
            1 => "#F39C12",
            2 => "#F39C12",
            3 => "#27AE60",
            _ => "#95A5A6"
        };

        // 手动控制界面
        public string ScrewdriverTopStatus => ScrewdriverStatus == 0 ? "ON" : "OFF";
        public string ScrewdriverTopStatusColor => ScrewdriverStatus == 0 ? "#27AE60" : "#E74C3C";
        public string ScrewdriverBottomStatus => ScrewdriverStatus == 3 ? "ON" : "OFF";
        public string ScrewdriverBottomStatusColor => ScrewdriverStatus == 3 ? "#27AE60" : "#E74C3C";

        [ObservableProperty]
        private ushort _screwResult; // 锁付结果
        partial void OnScrewResultChanged(ushort value)
        {
            OnPropertyChanged(nameof(ScrewResultText));
            OnPropertyChanged(nameof(ScrewResultColor));
        }
        public string ScrewResultText => ScrewResult switch
        {
            0 => "未锁付",
            1 => "OK",
            2 => "NG",
            _ => "未知"
        };
        public string ScrewResultColor => ScrewResult switch
        {
            0 => "#95A5A6",
            1 => "#27AE60",
            2 => "#E74C3C",
            _ => "#95A5A6"
        };

    }
}
