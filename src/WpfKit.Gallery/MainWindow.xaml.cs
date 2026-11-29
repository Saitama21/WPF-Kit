using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Wpf.Ui.Appearance;
using WpfKit.Core;
using WpfKit.Core.Controls;
using KitTheme = WpfKit.Core.Theme;

namespace WpfKit.Gallery;

public partial class MainWindow : Window
{
    private const string AllSections = "Все компоненты";
    private readonly Dictionary<Sample, (Border Card, StackPanel Preview)> samples = new();

    public MainWindow()
    {
        InitializeComponent();
        Themes.ItemsSource = Enum.GetValues<KitTheme>();
        Themes.SelectedItem = KitTheme.Graphite;

        foreach (var sample in Catalog.Samples)
        {
            var preview = (StackPanel)XamlReader.Parse(sample.Xaml);
            var card = CreateCard(sample, preview);
            samples.Add(sample, (card, preview));
            Cards.Children.Add(card);
        }

        Sections.ItemsSource = Catalog.Samples.Select(sample => sample.Section).Distinct().Prepend(AllSections);
        Sections.SelectedIndex = 0;
        Height = Math.Min(Height, SystemParameters.WorkArea.Height);
    }

    private Border CreateCard(Sample sample, StackPanel preview)
    {
        var body = new StackPanel();
        var title = new TextBlock
        {
            Text = sample.Title,
            FontSize = 19,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 12)
        };
        body.Children.Add(title);

        var feedback = new TextBlock { Margin = new Thickness(0, 6, 0, 0) };
        feedback.SetResourceReference(TextBlock.ForegroundProperty, "Kit.Brush.Muted");

        if (preview.Children[0] is Wpf.Ui.Controls.ContentDialog dialog)
        {
            preview.Children.Remove(dialog);
            dialog.DialogHost = DialogHost;
            var open = ActionButton("Открыть диалог");
            open.Click += async (_, _) =>
            {
                open.IsEnabled = false;
                try
                {
                    var result = await dialog.ShowAsync();
                    feedback.Text = result == Wpf.Ui.Controls.ContentDialogResult.Primary
                        ? "Действие подтверждено" : "Диалог закрыт";
                }
                finally
                {
                    open.IsEnabled = true;
                }
            };
            preview.Children.Add(open);
        }
        else
        {
            preview.AddHandler(System.Windows.Controls.Primitives.ButtonBase.ClickEvent,
                new RoutedEventHandler((_, args) =>
                {
                    if (args.OriginalSource is Button button && button.Content is string label)
                        feedback.Text = $"Нажато «{label}»";
                }));
        }

        body.Children.Add(preview);
        body.Children.Add(feedback);

        var source = new StackPanel();
        if (sample.Usage is string usage)
            source.Children.Add(new TextBlock { Text = usage, TextWrapping = TextWrapping.Wrap });

        var editor = new TextBox
        {
            Text = sample.Xaml,
            FontFamily = new FontFamily("Consolas"),
            IsReadOnly = true,
            TextWrapping = TextWrapping.NoWrap,
            MaxHeight = 220,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            Style = (Style)FindResource("Kit.Style.Input")
        };
        AutomationProperties.SetName(editor, $"XAML — {sample.Title}");
        source.Children.Add(editor);

        var copy = ActionButton("Копировать XAML");
        copy.Margin = new Thickness(0, 8, 0, 0);
        copy.Click += (_, _) =>
        {
            try
            {
                Clipboard.SetText(sample.Xaml);
                feedback.Text = "XAML скопирован";
            }
            catch (ExternalException)
            {
                feedback.Text = "Буфер обмена занят. Повтори или выдели код вручную.";
            }
        };
        source.Children.Add(copy);

        body.Children.Add(new Expander
        {
            Header = "XAML",
            Content = source,
            Margin = new Thickness(0, 12, 0, 0)
        });

        return new Border
        {
            Child = body,
            Style = (Style)FindResource("Kit.Style.Card"),
            Margin = new Thickness(0, 0, 0, 14)
        };
    }

    private Button ActionButton(string label) => new()
    {
        Content = label,
        HorizontalAlignment = HorizontalAlignment.Left,
        Style = (Style)FindResource("Kit.Style.Button")
    };

    private void ThemeChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Themes.SelectedItem is not KitTheme theme)
            return;

        var resources = Application.Current.Resources;
        ThemeManager.Apply(resources, theme);
        Resources["SliderTrackFill"] = resources["Kit.Brush.Track"];
        Resources["SliderTrackFillPointerOver"] = resources["Kit.Brush.Border"];
        Resources["SliderThumbBackground"] = resources["Kit.Brush.Accent"];
        Resources["SliderThumbBackgroundPointerOver"] = resources["Kit.Brush.Accent"];
        Resources["SliderOuterThumbBackground"] = resources["Kit.Brush.Surface"];
        var upstream = theme is KitTheme.Light or KitTheme.Material or KitTheme.Minimal
            ? ApplicationTheme.Light : ApplicationTheme.Dark;

        if (ApplicationThemeManager.GetAppTheme() != upstream)
            ApplicationThemeManager.Apply(upstream, Wpf.Ui.Controls.WindowBackdropType.None);
    }

    private void Navigate(object sender, SelectionChangedEventArgs e)
    {
        if (Sections.SelectedItem is not string section)
            return;

        foreach (var (sample, entry) in samples)
            entry.Card.Visibility = section == AllSections || section == sample.Section
                ? Visibility.Visible : Visibility.Collapsed;

        Heading.Text = section;
        CatalogScroll.ScrollToTop();
    }

    private void MinimizeWindow(object sender, RoutedEventArgs e) => SystemCommands.MinimizeWindow(this);

    private void ToggleMaximize(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
            SystemCommands.RestoreWindow(this);
        else
            SystemCommands.MaximizeWindow(this);
    }

    private void CloseWindow(object sender, RoutedEventArgs e) => SystemCommands.CloseWindow(this);

    internal void Smoke()
    {
        foreach (var theme in Enum.GetValues<KitTheme>())
        {
            Themes.SelectedItem = theme;
            UpdateLayout();
            if (Application.Current.Resources["Kit.Brush.Accent"] is not SolidColorBrush)
                throw new Exception($"Theme failed: {theme}");
        }

        Sections.SelectedItem = "Индикаторы";
        var preview = samples.Single(entry => entry.Key.Section == "Индикаторы").Value.Preview;
        var slider = (Slider)preview.Children[2];
        slider.Value = 100;
        UpdateLayout();
        var ring = (SegmentMeter)((Grid)preview.Children[0]).Children[0];
        if (ring.Value != 100 || ring.Filled != 32)
            throw new Exception("Segment meter binding failed");

        if (samples.Values.Count(entry => entry.Card.Visibility == Visibility.Visible) != 1)
            throw new Exception("Catalog filter failed");

        var image = new RenderTargetBitmap((int)Math.Ceiling(ActualWidth),
            (int)Math.Ceiling(ActualHeight), 96, 96, PixelFormats.Pbgra32);
        image.Render(this);
    }
}
