using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace TransGui.Controls;

/// <summary>Progress bar of an optional theme; the color can change with the state of the row.</summary>
public abstract partial class ThemedBar : Grid
{
    public abstract void Set(double percent, Brush brush);
}

/// <summary>Progress shown as a solid rounded gauge.</summary>
public sealed partial class GaugeBar : ThemedBar
{
    private readonly FillBar _fill;

    public GaugeBar(string trackBrush)
    {
        Background = Ui.Brush(trackBrush);
        CornerRadius = new Microsoft.UI.Xaml.CornerRadius(5);
        _fill = new FillBar(trackBrush);
        Children.Add(_fill);
    }

    public override void Set(double percent, Brush brush)
    {
        _fill.SetBrush(brush);
        _fill.Set(percent);
    }
}

/// <summary>
/// Progress shown as a row of small blocks. They are solid shapes on purpose: a repeating gradient
/// with transparent gaps makes WinUI dim everything that is drawn after it.
/// </summary>
public sealed partial class SegmentBar : ThemedBar
{
    private const double Block = 5, Step = 7;
    private readonly Microsoft.UI.Xaml.Shapes.Path _track = new(), _fill = new();
    private double _share = -1;

    public SegmentBar(string trackBrush)
    {
        _track.Fill = Ui.Brush(trackBrush);
        // Outside the normal layout, so that new shapes do not trigger layout passes of the row.
        var canvas = new Canvas();
        canvas.Children.Add(_track);
        canvas.Children.Add(_fill);
        Children.Add(canvas);
        SizeChanged += (_, _) => Draw();
    }

    public override void Set(double percent, Brush brush)
    {
        if (_fill.Fill != brush) _fill.Fill = brush;
        var share = Math.Clamp(percent, 0, 100) / 100;
        if (share == _share) return;
        _share = share;
        Draw();
    }

    private void Draw()
    {
        // The last block is always complete, so a finished bar has a clean end.
        var width = Math.Floor((ActualWidth - Block) / Step) * Step + Block;
        if (width < Block) return;
        _track.Data = Blocks(0, width);
        _fill.Data = Blocks(0, width * Math.Max(0, _share));
    }

    private GeometryGroup Blocks(double from, double to)
    {
        var group = new GeometryGroup();
        for (var x = from; x < to; x += Step)
            group.Children.Add(new RectangleGeometry { Rect = new Rect(x, 0, Math.Min(Block, to - x), ActualHeight) });
        return group;
    }
}
