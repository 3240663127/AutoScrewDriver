
using System.Windows.Controls;

namespace AutoScrewDriver.Views
{
    /// <summary>
    /// ProductionPage.xaml 的交互逻辑
    /// </summary>
    public partial class ProductionPage : Page
    {
        public ProductionPage()
        {
            InitializeComponent();
            DataContext = new ViewModels.ProductionViewModel();
        }
    }
}
