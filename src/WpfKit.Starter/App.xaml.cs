using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using WpfKit.Core;
namespace WpfKit.Starter;
public partial class App:Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        bool smoke=e.Args.Contains("--smoke-test");
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string log=Path.Combine(Path.GetTempPath(),"WpfKit.Starter-smoke.log");
        void Fail(Exception ex){try{Diagnostics.Append(log,ex.ToString());}catch{}if(!smoke)MessageBox.Show(ex.Message);Shutdown(1);}
        DispatcherUnhandledException+=(_,a)=>{a.Handled=true;Fail(a.Exception);};
        try{
            base.OnStartup(e);ThemeManager.Apply(Resources,Theme.Graphite);
            var panel=new StackPanel{Margin=new Thickness(28)};
            var heading=new TextBlock{Text="Новое приложение",FontSize=26};heading.SetResourceReference(TextBlock.ForegroundProperty,"Kit.Brush.Text");panel.Children.Add(heading);
            var button=new Button{Content="Начать",Style=(Style)FindResource("Kit.Style.PrimaryButton"),Margin=new Thickness(0,18,0,0)};
            button.Click+=(_,_)=>heading.Text="Готово";panel.Children.Add(button);
            var w=new Window{Title="WPF-Kit Starter",Width=430,Height=240,Content=panel,WindowStartupLocation=WindowStartupLocation.CenterScreen};w.SetResourceReference(Window.BackgroundProperty,"Kit.Brush.Background");MainWindow=w;w.Show();
            if(smoke)Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>{try{button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));if(heading.Text!="Готово")throw new Exception("Starter failed");Diagnostics.Append(log,"SMOKE PASS");Shutdown(0);}catch(Exception ex){Fail(ex);}}));
            else ShutdownMode=ShutdownMode.OnMainWindowClose;
        }catch(Exception ex){Fail(ex);}
    }
}