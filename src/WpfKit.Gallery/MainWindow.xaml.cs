using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WpfKit.Core;
namespace WpfKit.Gallery;
public partial class MainWindow : Window
{
    public MainWindow(){InitializeComponent();Themes.SelectedIndex=0;MaxHeight=SystemParameters.WorkArea.Height;Height=Math.Min(Height,MaxHeight);}
    private void ThemeChanged(object sender,SelectionChangedEventArgs e){if(Themes is not null && Themes.SelectedIndex>=0)ThemeManager.Apply(Application.Current.Resources,(Theme)Themes.SelectedIndex);}
    private void Navigate(object sender,RoutedEventArgs e)
    {
        int page=int.Parse((string)((Button)sender).Tag);
        Border[] sections=[Overview,Buttons,Indicators,Fluent];
        for(int i=0;i<sections.Length;i++)sections[i].Visibility=page==0||page==i?Visibility.Visible:Visibility.Collapsed;
        Heading.Text=new[]{"Обзор компонентов","Кнопки и ввод","Индикаторы","Fluent / WPF UI"}[page];
    }
    private void DemoClick(object sender,RoutedEventArgs e)=>Status.Text="Нажато: "+((Button)sender).Content;
    private void ResetDemo(object sender,RoutedEventArgs e){Progress.Value=0;SampleInput.Text="";Status.Text="Сброс выполнен";}
    private void FluentClick(object sender,RoutedEventArgs e)=>FluentStatus.Text="WPF UI: кнопка работает";
    internal void Smoke()
    {
        for(int i=0;i<4;i++){Themes.SelectedIndex=i;UpdateLayout();if(Application.Current.Resources["Kit.Brush.Accent"] is not SolidColorBrush)throw new Exception("Theme failed");}
        Progress.Value=100;UpdateLayout();
        if(RingMeter.Value!=100||RingMeter.Filled!=32)throw new Exception("Binding failed");
        FluentButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if(FluentStatus.Text!="WPF UI: кнопка работает")throw new Exception("Fluent button failed");
        var image=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth),(int)Math.Ceiling(ActualHeight),96,96,PixelFormats.Pbgra32);image.Render(this);
    }
}