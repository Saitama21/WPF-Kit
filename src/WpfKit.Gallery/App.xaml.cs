using System.IO;
using System.Windows;
using System.Windows.Threading;
using WpfKit.Core;
namespace WpfKit.Gallery;
public partial class App:Application
{
    private bool smoke;
    private string LogPath=>smoke?Path.Combine(Path.GetTempPath(),"WpfKit.Gallery-smoke.log"):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WpfKit","startup.log");
    protected override void OnStartup(StartupEventArgs e)
    {
        smoke=e.Args.Contains("--smoke-test");ShutdownMode=ShutdownMode.OnExplicitShutdown;
        DispatcherUnhandledException+=(_,a)=>{a.Handled=true;Fail(a.Exception);};
        try{
            base.OnStartup(e);ThemeManager.Apply(Resources,Theme.Graphite);
            var window=new MainWindow();MainWindow=window;window.Show();
            if(smoke)Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>{try{window.Smoke();Diagnostics.Append(LogPath,"SMOKE PASS");Shutdown(0);}catch(Exception ex){Fail(ex);}}));
            else ShutdownMode=ShutdownMode.OnMainWindowClose;
        }catch(Exception ex){Fail(ex);}
    }
    private void Fail(Exception ex){try{Diagnostics.Append(LogPath,ex.ToString());}catch{}if(!smoke)MessageBox.Show(ex.Message+"\n"+LogPath,"WPF-Kit");Shutdown(1);}
}