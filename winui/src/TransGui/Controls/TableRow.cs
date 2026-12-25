using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace TransGui.Controls;

/// <summary>Lays out the cells of one table row and updates them in place.</summary>
public sealed partial class TableRow : Panel
{
    // The indent equals the left padding of the list items.
    private const double StripeIndent = 12, StripeWidth = 8000;
    private readonly List<(TableColumn Column, FrameworkElement Cell)> _cells = [];
    private TableView? _table;
    private int _version = -1;
    private Border? _stripe;

    /// <summary>
    /// Shades every second row in the optional themes. The stripe is part of the row, because the
    /// list item does not draw its own background.
    /// </summary>
    public void SetStripe(bool on)
    {
        if (!on && _stripe is null) return;
        _stripe ??= new Border { Background = Ui.Brush("SubtleFillColorSecondaryBrush"), IsHitTestVisible = false };
        if (!Children.Contains(_stripe)) Children.Insert(0, _stripe);
        _stripe.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
    }

    public void Bind(TableView table, object item)
    {
        if (_table != table || _version != table.LayoutVersion)
        {
            (_table, _version) = (table, table.LayoutVersion);
            Children.Clear();
            _cells.Clear();
            foreach (var c in table.Columns.Where(c => c.Visible))
            {
                var cell = c.CreateCell?.Invoke() ?? new TextBlock
                {
                    TextTrimming = TextTrimming.CharacterEllipsis, TextWrapping = TextWrapping.NoWrap,
                    VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 8, 0),
                    TextAlignment = c.Align switch { CellAlign.Right => TextAlignment.Right, CellAlign.Center => TextAlignment.Center, _ => TextAlignment.Left }
                };
                _cells.Add((c, cell));
                Children.Add(cell);
            }
        }
        foreach (var (column, cell) in _cells)
        {
            if (cell is TextBlock t && column.CreateCell is null)
            {
                var text = column.Text(item);
                if (t.Text != text) t.Text = text;
                if (t.FontSize != table.RowFontSize) t.FontSize = table.RowFontSize;
            }
            column.UpdateCell?.Invoke(cell, item);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (_table is null) return new Size(0, 0);
        _stripe?.Measure(new Size(StripeWidth, _table.RowHeight));
        double width = 0;
        foreach (var (column, cell) in _cells)
        {
            cell.Measure(new Size(column.Width, _table.RowHeight));
            width += column.Width;
        }
        return new Size(width, _table.RowHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        // Starts at the edge of the list and is cut off by it on the other side.
        _stripe?.Arrange(new Rect(-StripeIndent, 0, StripeWidth, finalSize.Height));
        double x = 0;
        foreach (var (column, cell) in _cells)
        {
            cell.Arrange(new Rect(x, 0, column.Width, finalSize.Height));
            x += column.Width;
        }
        return finalSize;
    }
}
