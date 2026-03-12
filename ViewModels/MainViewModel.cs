using AutoScrewDriver.Events;
using AutoScrewDriver.Models;
using AutoScrewDriver.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NLog;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace AutoScrewDriver.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly Logger _logger = LogManager.GetCurrentClassLogger();
        public PlcDataModel PlcData => App.PlcData;
        public string Address
        {
            get 
            {
                return $"{GlobalTcpData.Ip}:{GlobalTcpData.Port}";
            }
        }

        [ObservableProperty]
        private Page _currentPage;
        [ObservableProperty]
        private MenuItemModel _selectedMenuItem;

        public ObservableCollection<MenuItemModel> MenuItems { get; } =
        [
            new MenuItemModel { Icon = "🏠", Title= "主页"},
            new MenuItemModel { Icon = "🖐️", Title= "手动控制"},
            new MenuItemModel { Icon = "⚙", Title= "参数设置"},
            new MenuItemModel { Icon = "📊", Title= "产量统计"},
        ];

        public MainViewModel()
        {
            GlobalEvents.EventData += ReceiveEventHandler;
            _selectedMenuItem = MenuItems[0];
            _currentPage = new HomePage();
        }

        partial void OnSelectedMenuItemChanged(MenuItemModel value)
        {
            if (value != null)
            {
                NavigateToPage(value.Title);
            }
        }

        private async void ReceiveEventHandler(object sender, EventHandlerArgs e)
        {
            if (e.IsLog)
            {
                if (e.IsError)
                {
                    _logger.Error($"位置{sender?.ToString() ?? ""} - {e.Message}");
                }
                else
                {
                    _logger.Info($"位置{sender?.ToString() ?? ""} - {e.Message}");
                }
            }
            if (e.IsShow)
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    MessageBox.Show($"位置{ sender?.ToString() ?? "null" }{e.Message}");
                });
            }
        }

        [RelayCommand]
        private void NavigateToPage(string title)
        {
            CurrentPage = title switch
            {
                "主页" => new Views.HomePage(),
                "手动控制" => new Views.ManualControlPage(),
                "参数设置" => new Views.ParameterPage(),
                "产量统计" => new Views.ProductionPage(),
                _ => CurrentPage
            };
        }
    }
}
