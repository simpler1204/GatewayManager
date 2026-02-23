using Avalonia.Controls;
using Avalonia.Interactivity;
using GatewayManager.ViewModels;
using ScottPlot;
using ScottPlot.Avalonia;
using ScottPlot.Plottables;
using System.Linq;

namespace GatewayManager.Views;

public partial class MainWindow : Window
{
    private DataStreamer? _cpuStreamer;
    private DataStreamer? _memStreamer;
    private MainWindowViewModel? _oldViewModel;

    public MainWindow()
    {
        InitializeComponent();
        
        // Setup initial plot style
        CpuPlot.Plot.Title("CPU Usage History");
        CpuPlot.Plot.YLabel("Usage (%)");
        CpuPlot.Plot.XLabel("Time");
        CpuPlot.Plot.Axes.SetLimitsY(0, 100);
        
        _cpuStreamer = CpuPlot.Plot.Add.DataStreamer(120);
        _cpuStreamer.Color = Colors.Red;
        _cpuStreamer.ViewScrollLeft();

        MemPlot.Plot.Title("Memory Usage History");
        MemPlot.Plot.YLabel("Usage (%)");
        MemPlot.Plot.XLabel("Time");
        MemPlot.Plot.Axes.SetLimitsY(0, 100);
        
        _memStreamer = MemPlot.Plot.Add.DataStreamer(120);
        _memStreamer.Color = Colors.Green;
        _memStreamer.ViewScrollLeft();
    }
    
    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);
        
        // 이전에 연결된 ViewModel이 있다면 구독 해제
        if (_oldViewModel != null)
        {
            _oldViewModel.StatsUpdated -= OnStatsUpdated;
        }

        if (DataContext is MainWindowViewModel vm)
        {
            _oldViewModel = vm;
            vm.StatsUpdated += OnStatsUpdated;
        }
    }

    private void OnStatsUpdated()
    {
        if (DataContext is MainWindowViewModel vm)
        {
            if (vm.CpuData.Count > 0)
            {
                _cpuStreamer?.Add(vm.CpuData.Last());
                CpuPlot.Refresh();
            }

            if (vm.MemoryData.Count > 0)
            {
                _memStreamer?.Add(vm.MemoryData.Last());
                MemPlot.Refresh();
            }
        }
    }
}
