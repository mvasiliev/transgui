using Microsoft.UI.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using TransGui.Controls;
using TransGui.Services;
using Windows.UI.ViewManagement;

namespace TransGui.Themes;

/// <summary>
/// The optional looks. The theme is chosen once at startup; with the default theme every method
/// here leaves the controls as they are.
/// </summary>
internal static class AppTheme
{
    public const string SettingKey = "Theme";
    private const string DeepField = "DeepField", FlightDeck = "FlightDeck";

    /// <summary>Stored value and caption of each theme; the first one is the default.</summary>
    public static readonly (string Value, string Caption)[] All = [("", "Default"), (DeepField, "Deep Field"), (FlightDeck, "Flight Deck")];

    private static string _current = "";

    public static bool IsCustom => _current.Length > 0;
    public static bool IsDeepField => _current == DeepField;
    public static bool IsFlightDeck => _current == FlightDeck;

    /// <summary>Position in <see cref="All"/>; unknown values count as the default theme.</summary>
    public static int IndexOf(string value) => Math.Max(0, Array.FindIndex(All, t => t.Value == value));

    /// <summary>Must run in the application constructor: the base theme cannot be changed later.</summary>
    public static void Choose(Application app)
    {
        // Contrast themes are an accessibility setting and always win.
        _current = new AccessibilitySettings().HighContrast ? "" : All[IndexOf(AppEnvironment.Ini.ReadString("Interface", SettingKey))].Value;
        if (IsCustom) app.RequestedTheme = IsDeepField ? ApplicationTheme.Dark : ApplicationTheme.Light;
    }

    public static void LoadResources(Application app)
    {
        if (IsCustom) app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"ms-appx:///Themes/{_current}.xaml") });
    }

    public static void ApplyWindow(Window window, Grid root, params Border[] panels)
    {
        if (!IsCustom) return;
        window.SystemBackdrop = null;
        // The title bar lies on a dark sky in both themes.
        window.AppWindow.TitleBar.PreferredTheme = TitleBarTheme.Dark;
        if (IsDeepField)
        {
            var sky = new SpaceBackdrop();
            Grid.SetRowSpan(sky, Math.Max(1, root.RowDefinitions.Count));
            root.Children.Insert(0, sky);
            foreach (var p in panels) AddBrackets(p);
            return;
        }
        root.Background = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0xCF, 0xD5, 0xDA));
        foreach (var p in panels)
        {
            p.CornerRadius = new CornerRadius(10);
            // The thicker lower edge makes the panels look raised.
            p.BorderThickness = new Thickness(1, 1, 1, 2);
        }
    }

    /// <summary>Flight Deck only: the sky with its stripe behind the rows above the body.</summary>
    public static void ApplyHeader(Grid root, Grid toolbar, Grid body)
    {
        if (!IsFlightDeck) return;
        var orbit = new OrbitBackdrop();
        Grid.SetRowSpan(orbit, Grid.GetRow(body));
        root.Children.Insert(0, orbit);
        toolbar.Padding = new Thickness(8, 2, 8, 16);
        body.Padding = new Thickness(8, 8, 8, 0);
    }

    public static void ApplyMenu(MenuBar menu)
    {
        if (!IsFlightDeck) return;
        foreach (var item in menu.Items) item.Foreground = Ui.Brush("SkyTextBrush");
    }

    /// <summary>Flight Deck only: tabs like folder tabs on the dark strip of the details panel.</summary>
    public static void ApplyTabs(Border panel, SelectorBar tabs, ProgressRing busy)
    {
        if (!IsFlightDeck) return;
        // The bar is only as wide as its tabs, so the strip is drawn behind it.
        ((Grid)panel.Child).Children.Insert(0, new Border { Background = Ui.Brush("HeaderBackgroundBrush") });
        tabs.Padding = new Thickness(8, 4, 8, 0);
        busy.Foreground = Ui.Brush("HighlightBrush");
        var r = tabs.Resources;
        r["SelectorBarItemBackgroundSelected"] = Ui.Brush("LayerFillColorDefaultBrush");
        r["SelectorBarItemBackgroundPointerOver"] = Ui.Brush("MenuBarItemBackgroundPointerOver");
        r["SelectorBarItemForegroundSelected"] = Ui.Brush("HeadingForegroundBrush");
        foreach (var state in new[] { "", "PointerOver", "Pressed" }) r["SelectorBarItemForeground" + state] = Ui.Brush("HeaderForegroundBrush");
        r["SelectorBarItemPillFill"] = Ui.Brush("HighlightBrush");
        foreach (var item in tabs.Items)
        {
            item.CornerRadius = new CornerRadius(6, 6, 0, 0);
            item.FontFamily = DisplayFont;
            item.FontWeight = FontWeights.Bold;
            item.FontSize = 16;
        }
    }

    /// <summary>Flight Deck only: the chosen filter is a solid orange key.</summary>
    public static void ApplyFilters(ListView filters)
    {
        if (!IsFlightDeck) return;
        filters.Resources["ListViewItemBackgroundSelected"] = Ui.Brush("HighlightBrush");
        filters.Resources["ListViewItemBackgroundSelectedPointerOver"] = Ui.Brush("HighlightPointerOverBrush");
        filters.Resources["ListViewItemBackgroundSelectedPressed"] = Ui.Brush("HighlightBrush");
    }

    /// <summary>Bright corner marks on the edge of a panel.</summary>
    private static void AddBrackets(Border panel)
    {
        panel.CornerRadius = new CornerRadius(0);
        var content = panel.Child;
        panel.Child = null;
        var host = new Grid();
        host.Children.Add(content);
        foreach (var (h, v) in new[]
                 {
                     (HorizontalAlignment.Left, VerticalAlignment.Top), (HorizontalAlignment.Right, VerticalAlignment.Top),
                     (HorizontalAlignment.Left, VerticalAlignment.Bottom), (HorizontalAlignment.Right, VerticalAlignment.Bottom)
                 })
        {
            var (left, top) = (h == HorizontalAlignment.Left, v == VerticalAlignment.Top);
            host.Children.Add(new Border
            {
                Width = 14, Height = 14, HorizontalAlignment = h, VerticalAlignment = v, Margin = new Thickness(-1), IsHitTestVisible = false,
                BorderBrush = Ui.Brush("AccentFillColorDefaultBrush"),
                BorderThickness = new Thickness(left ? 2 : 0, top ? 2 : 0, left ? 0 : 2, top ? 0 : 2)
            });
        }
        panel.Child = host;
    }

    public static void ApplyTool(Control tool, string? iconBrush = null)
    {
        if (!IsCustom) return;
        tool.Background = Ui.Brush("ToolBackgroundBrush");
        tool.BorderBrush = Ui.Brush("ToolBorderBrush");
        // Flight Deck buttons are keycaps with a visible lower edge.
        tool.BorderThickness = IsDeepField ? new Thickness(1) : new Thickness(0, 0, 0, 2);
        tool.CornerRadius = new CornerRadius(IsDeepField ? 0 : 6);
        if (iconBrush is null || tool is not ContentControl { Content: FontIcon icon }) return;
        // A disabled button keeps the usual dimmed icon.
        void Tint()
        {
            if (tool.IsEnabled) icon.Foreground = Ui.Brush(iconBrush);
            else icon.ClearValue(IconElement.ForegroundProperty);
        }
        tool.IsEnabledChanged += (_, _) => Tint();
        Tint();
    }

    public static void ApplyHeading(TextBlock text)
    {
        if (!IsCustom) return;
        ApplyDisplayFont(text);
        text.Foreground = Ui.Brush("HeadingForegroundBrush");
        if (IsFlightDeck) (text.FontSize, text.FontWeight) = (18, FontWeights.Bold);
    }

    public static void ApplyColumnTitle(TextBlock text)
    {
        if (!IsCustom) return;
        ApplyDisplayFont(text);
        text.Foreground = Ui.Brush("HeaderForegroundBrush");
        // The condensed font needs a larger size to read as well as the others.
        if (IsFlightDeck) (text.FontSize, text.FontWeight) = (15, FontWeights.Bold);
    }

    private static FontFamily DisplayFont => (FontFamily)Application.Current.Resources["DisplayFontFamily"];

    public static void ApplyDisplayFont(TextBlock text)
    {
        if (IsCustom) text.FontFamily = DisplayFont;
    }

    /// <summary>Colors the text of a table cell; the default theme keeps plain text.</summary>
    public static void Tint(FrameworkElement cell, string brush)
    {
        if (IsCustom && cell is TextBlock t) t.Foreground = Ui.Brush(brush);
    }
}
