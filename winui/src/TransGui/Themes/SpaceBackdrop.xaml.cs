using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace TransGui.Themes;

/// <summary>Star field, nebulae and a ringed planet behind the main window. It never moves.</summary>
public sealed partial class SpaceBackdrop : UserControl
{
    // Stars are placed once for the largest usual screen, so resizing does not shift them.
    private const int FieldWidth = 3840, FieldHeight = 2160, StarsPerLayer = 380;
    // Below this width the planet would sit behind the toolbar buttons.
    private const double PlanetMinWidth = 1080;

    public SpaceBackdrop()
    {
        InitializeComponent();
        StarField.Fill(Stars, 4242, FieldWidth, FieldHeight, StarsPerLayer);
        SizeChanged += (_, e) =>
        {
            Planet.Visibility = e.NewSize.Width >= PlanetMinWidth ? Visibility.Visible : Visibility.Collapsed;
            Clip = new RectangleGeometry { Rect = new Rect(new Point(0, 0), e.NewSize) };
        };
    }
}
