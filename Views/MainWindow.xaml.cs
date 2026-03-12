using AutoScrewDriver.Services;
using System.ComponentModel;
using System.Windows;


namespace AutoScrewDriver.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ViewModels.MainViewModel();
        }

        private async void Window_Closing(object sender, CancelEventArgs e)
        {
            try { 
                int result = await WorkController.SaveProdution();
                if (result > 0)
                {
                    // 保存成功，允许关闭
                }
                else
                {
                    // 保存失败，询问用户
                    var confirm = MessageBox.Show("保存失败，是否仍然退出？",
                        "提示", MessageBoxButton.YesNo);
                    if (confirm == MessageBoxResult.No)
                    {
                        e.Cancel = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存时发生错误: {ex.Message}");
            }
}
    }
}