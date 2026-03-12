using AutoScrewDriver.Models;
using AutoScrewDriver.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace AutoScrewDriver.ViewModel
{
    public partial class HomeViewModel: ObservableObject
    {
        private readonly WorkController _workController;
        public HomeViewModel(WorkController workController)
        {
            _workController = workController;
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += (s, e) => NowTime = DateTime.Now;
            _timer.Start();
            _updateAlarmsTimer = new Timer(_ => UpdateAlarmsLog(), null, 0, 30000);
        }
        public PlcDataModel PlcData => App.PlcData;

        [ObservableProperty]
        private DateTime _nowTime = DateTime.Now;
        private DispatcherTimer _timer;

        [ObservableProperty]
        private ObservableCollection<AlarmLog> _recentAlarms = [];
        private Timer _updateAlarmsTimer;
        [RelayCommand]
        private async void Start()
        {
            if (PlcData.DeviceStatus == 1)
            {
                await _workController.Stop();
            }
            else
            {
                await _workController.Start();
            }
        }

        [RelayCommand]
        private async void ChangeMode()
        {
            if (PlcData.DeviceStatus == 2)
            {
                await _workController.ChangeAutoMode();
            }
            else
            {
                await _workController.ChangeManualMode();
            }
        }

        private async void UpdateAlarmsLog()
        {
            var list = await DbService.GetAllAlarms();
            RecentAlarms = new ObservableCollection<AlarmLog>(list);
        }


    }
}
