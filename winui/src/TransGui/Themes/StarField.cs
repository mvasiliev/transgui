using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;

namespace TransGui.Themes;

internal static class StarField
{
    /// <summary>Adds stars of four sizes. The same seed always gives the same sky.</summary>
    public static void Fill(Canvas canvas, int seed, int width, int height, int perLayer)
    {
        var random = new Random(seed);
        foreach (var (radius, opacity) in new[] { (0.6, 0.45), (0.8, 0.6), (0.9, 0.85), (1.4, 0.95) })
        {
            var sky = new GeometryGroup();
            for (var i = 0; i < perLayer; i++)
                sky.Children.Add(new EllipseGeometry { Center = new Point(random.Next(width), random.Next(height)), RadiusX = radius, RadiusY = radius });
            canvas.Children.Add(new Microsoft.UI.Xaml.Shapes.Path { Data = sky, Fill = new SolidColorBrush(Color.FromArgb(255, 223, 234, 255)), Opacity = opacity });
        }
    }
}
