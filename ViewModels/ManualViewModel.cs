using AutoScrewDriver.Events;
using AutoScrewDriver.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoScrewDriver.ViewModels
{
    public partial class ManualViewModel : ObservableObject
    {
        public PlcDataModel PlcData => App.PlcData;
        private readonly Services.ManualControlService _manualControlService;

        public ManualViewModel()
        {
            _manualControlService = new Services.ManualControlService(App.GlobalModbus);
        }

        [RelayCommand]
        private async void Start()
        {
            await _manualControlService.Start();
        }

        [RelayCommand]
        private async void Pause()
        {
            await _manualControlService.Pause();
        }

        [RelayCommand]
        private async void Stop()
        {
            await _manualControlService.Stop();
        }

        [RelayCommand]
        private async void StopReset() 
        { 
            await _manualControlService.StopReset();
        }

        [RelayCommand]
        private async void OpFixtureVM(string op)
        {
            if (int.TryParse(op, out int operation))
            {
                await _manualControlService.OpFixture(operation);
            }
            else
            {
                // 显示错误
                GlobalEvents.OnEvent(this, new EventHandlerArgs($"无效的操作参数: {op}", true, true));
            }
        }

    }

    
}
