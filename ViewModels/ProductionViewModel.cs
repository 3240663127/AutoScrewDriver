using AutoScrewDriver.Events;
using AutoScrewDriver.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using AutoScrewDriver.Models;

namespace AutoScrewDriver.ViewModels
{
    public partial class ProductionViewModel : ObservableObject
    {
        [ObservableProperty]
        private DateTime _currentDate = DateTime.Now;

        [ObservableProperty]
        private int _maxDailyProduction = 1820;

        [ObservableProperty]
        private double _maxGoodRate = 98.8;

        [ObservableProperty]
        private double _minBadRate = 1.2;

        [ObservableProperty]
        private ISeries[] series;

        [ObservableProperty]
        private Axis[] xAxes;

        [ObservableProperty]
        private Axis[] yAxes;

        public PlcDataModel PlcData => App.PlcData;

        // 产量数据
        private int[] productionData = new int[7];
        private double[] goodRateData = new double[7];
        private double[] badRateData = new double[7];
        private string[] dateLabels = new string[7];

        public ProductionViewModel()
        {
            SetDate();
            Task.Run(async () => await LoadDataAsync());
        }

        private async Task LoadDataAsync()
        {
            await SetData();
            InitializeChart();
        }

        private void SetDate()
        {
            DateTime today = DateTime.Today;
            for (int i = 6; i >= 1; i--)
            {
                DateTime date = today.AddDays(-i);
                dateLabels[6 - i] = date.ToString("MM-dd");
            }
            dateLabels[6] = "今日";
        }

        private async Task SetData()
        {
            try
            {
                var productions = await DbService.GetLast7DaysProducts();
                productions = productions.OrderBy(p => p.Date).ToList();

                for (int i = 0; i < productions.Count; i++)
                {
                    var p = productions[i];
                    productionData[i] = p.Production;
                    goodRateData[i] = (int)(p.Production > 0 ? p.GoodProduction * 100.0 / p.Production : 0);
                    badRateData[i] = (int)(p.Production > 0 ? p.BadProduction * 100.0 / p.Production : 0);

                }
                

                // 更新最大值
                MaxDailyProduction = (int)productionData.Max();
                MaxGoodRate = goodRateData.Max();
                MinBadRate = badRateData.Min();
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(this, new EventHandlerArgs($"数据加载失败: {ex.Message}"));
            }
        }

        private void InitializeChart()
        {
            // 柱状图：日产量
            var columnSeries = new ColumnSeries<int>
            {
                Name = "日产量",
                Values = productionData,
                Fill = new SolidColorPaint(SKColor.Parse("#3498DB")),
                Stroke = null,
                MaxBarWidth = 30,
                DataLabelsPaint = new SolidColorPaint(SKColors.Black)
                {
                    SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei"),
                },
                TooltipLabelFormatter = null,
                
            }; 

            // 折线图：良品率
            var goodLineSeries = new LineSeries<double>
            {
                Name = "良品率",
                Values = goodRateData,
                Stroke = new SolidColorPaint(SKColor.Parse("#27AE60")) { StrokeThickness = 3 },
                Fill = null,
                GeometrySize = 8,
                GeometryStroke = new SolidColorPaint(SKColor.Parse("#27AE60")),
                GeometryFill = new SolidColorPaint(SKColor.Parse("#27AE60")),
                ScalesYAt = 1,
                DataLabelsPaint = new SolidColorPaint(SKColors.Black)
                {
                    SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei"),
                },
                TooltipLabelFormatter = null
            };

            // 折线图：不良品率
            var badLineSeries = new LineSeries<double>
            {
                Name = "不良率",
                Values = badRateData,
                Stroke = new SolidColorPaint(SKColor.Parse("#E74C3C")) { StrokeThickness = 3 },
                Fill = null,
                GeometrySize = 8,
                GeometryStroke = new SolidColorPaint(SKColor.Parse("#E74C3C")),
                GeometryFill = new SolidColorPaint(SKColor.Parse("#E74C3C")),
                ScalesYAt = 1,
                DataLabelsPaint = new SolidColorPaint(SKColors.Black)
                {
                    SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei"),
                },
                TooltipLabelFormatter = null
            };

            Series = new ISeries[] { columnSeries, goodLineSeries, badLineSeries };

            // X轴
            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = dateLabels,
                    TextSize = 11,
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#E0E0E0")) { StrokeThickness = 0.5f },
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#7F8C8D"))
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                }
            };

            // Y轴（左边产量，右边比率）
            YAxes = new Axis[]
            {
                new Axis
                {
                    Name = "产量 (个)",
                    MinLimit = 0,
                    MaxLimit = 500000,
                    NamePaint = new SolidColorPaint(SKColor.Parse("#3498DB"))
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#3498DB"))
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                    TextSize = 11,
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#E0E0E0")) { StrokeThickness = 0.5f }
                },
                new Axis
                {
                    Name = "比率 (%)",
                    MinLimit = 0,
                    MaxLimit = 100,
                    Position = LiveChartsCore.Measure.AxisPosition.End,
                    NamePaint = new SolidColorPaint(SKColor.Parse("#E74C3C"))
                    {
                        SKTypeface = SKTypeface.FromFamilyName("Microsoft YaHei")
                    },
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#E74C3C")),
                    TextSize = 11,
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#E0E0E0")) { StrokeThickness = 0.5f }
                }
            };
        }

        [RelayCommand]
        private async Task Refresh()
        {
            CurrentDate = DateTime.Now;
            SetDate();
            await SetData();
            InitializeChart();
        }
    }
}