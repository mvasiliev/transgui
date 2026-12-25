using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace TransGui.Themes;

/// <summary>Planet horizon, moon and satellite behind the title bar, the menu and the toolbar.</summary>
public sealed partial class OrbitBackdrop : UserControl
{
    // Below this width the satellite would sit behind the window title.
    private const double SatelliteMinWidth = 1000;
    // Below this width the planet moves aside, so that the menu stays on the dark sky.
    private const double PlanetMinWidth = 960;

    public OrbitBackdrop()
    {
        InitializeComponent();
        StarField.Fill(Stars, 999, 3840, 240, 85);
        SizeChanged += (_, e) =>
        {
            Satellite.Visibility = e.NewSize.Width >= SatelliteMinWidth ? Visibility.Visible : Visibility.Collapsed;
            PlanetShift.X = Math.Max(0, PlanetMinWidth - e.NewSize.Width);
            Clip = new RectangleGeometry { Rect = new Rect(new Point(0, 0), e.NewSize) };
        };
    }
}
