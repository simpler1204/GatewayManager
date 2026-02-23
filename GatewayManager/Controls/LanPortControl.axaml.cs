using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using GatewayManager.Models;

namespace GatewayManager.Controls;

public partial class LanPortControl : UserControl
{
    public static readonly StyledProperty<string> PortNameProperty =
        AvaloniaProperty.Register<LanPortControl, string>(nameof(PortName), "LAN");

    public string PortName
    {
        get => GetValue(PortNameProperty);
        set => SetValue(PortNameProperty, value);
    }

    public static readonly StyledProperty<PortState> StateProperty =
        AvaloniaProperty.Register<LanPortControl, PortState>(nameof(State), PortState.Idle);

    public PortState State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public LanPortControl()
    {
        InitializeComponent();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == PortNameProperty)
        {
            if (PortLabel != null)
            {
                PortLabel.Text = change.GetNewValue<string>();
            }
        }
        else if (change.Property == StateProperty)
        {
            if (change.NewValue is PortState newState)
            {
                UpdateLeds(newState);
            }
        }
    }

    private void UpdateLeds(PortState state)
    {
        if (LinkLed == null || ActLed == null) return;

        switch (state)
        {
            case PortState.Idle:
                LinkLed.Fill = SolidColorBrush.Parse("#444");
                ActLed.Fill = SolidColorBrush.Parse("#444");
                break;
            case PortState.Connected:
                LinkLed.Fill = Brushes.Green;
                ActLed.Fill = SolidColorBrush.Parse("#444");
                break;
            case PortState.Active:
                LinkLed.Fill = Brushes.Green;
                ActLed.Fill = Brushes.Orange;
                break;
            case PortState.Error:
                LinkLed.Fill = Brushes.Red;
                ActLed.Fill = Brushes.Red;
                break;
        }
    }
}
