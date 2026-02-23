using Avalonia;
using Avalonia.Controls;
using GatewayManager.Models;

namespace GatewayManager.Controls;

public partial class Moxa8410Control : UserControl
{
    // Serial Ports
    public static readonly StyledProperty<PortState> Serial1StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial1State));
    public PortState Serial1State { get => GetValue(Serial1StateProperty); set => SetValue(Serial1StateProperty, value); }

    public static readonly StyledProperty<PortState> Serial2StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial2State));
    public PortState Serial2State { get => GetValue(Serial2StateProperty); set => SetValue(Serial2StateProperty, value); }

    public static readonly StyledProperty<PortState> Serial3StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial3State));
    public PortState Serial3State { get => GetValue(Serial3StateProperty); set => SetValue(Serial3StateProperty, value); }

    public static readonly StyledProperty<PortState> Serial4StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial4State));
    public PortState Serial4State { get => GetValue(Serial4StateProperty); set => SetValue(Serial4StateProperty, value); }

    public static readonly StyledProperty<PortState> Serial5StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial5State));
    public PortState Serial5State { get => GetValue(Serial5StateProperty); set => SetValue(Serial5StateProperty, value); }

    public static readonly StyledProperty<PortState> Serial6StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial6State));
    public PortState Serial6State { get => GetValue(Serial6StateProperty); set => SetValue(Serial6StateProperty, value); }

    public static readonly StyledProperty<PortState> Serial7StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial7State));
    public PortState Serial7State { get => GetValue(Serial7StateProperty); set => SetValue(Serial7StateProperty, value); }

    public static readonly StyledProperty<PortState> Serial8StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Serial8State));
    public PortState Serial8State { get => GetValue(Serial8StateProperty); set => SetValue(Serial8StateProperty, value); }

    // LAN Ports
    public static readonly StyledProperty<PortState> Lan1StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Lan1State));
    public PortState Lan1State { get => GetValue(Lan1StateProperty); set => SetValue(Lan1StateProperty, value); }

    public static readonly StyledProperty<PortState> Lan2StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Lan2State));
    public PortState Lan2State { get => GetValue(Lan2StateProperty); set => SetValue(Lan2StateProperty, value); }

    public static readonly StyledProperty<PortState> Lan3StateProperty = AvaloniaProperty.Register<Moxa8410Control, PortState>(nameof(Lan3State));
    public PortState Lan3State { get => GetValue(Lan3StateProperty); set => SetValue(Lan3StateProperty, value); }

    public Moxa8410Control()
    {
        InitializeComponent();
    }
}
