using System.IO;
using System.Windows;
using WpfKit.Core;
using WpfKit.Core.Controls;
internal static class Program
{
    [STAThread] static void Main()
    {
        static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
        var m=new SegmentMeter{Value=200,Segments=32};Check(m.Value==100&&m.Filled==32,"clamp max");
        m.Value=-1;Check(m.Value==0&&m.Filled==0,"clamp min");m.Value=double.NaN;Check(m.Value==0,"NaN");
        m.Value=50;Check(m.Filled==16,"half");m.Segments=0;Check(m.Segments==1,"minimum segment");
        var r=new ResourceDictionary();foreach(Theme t in Enum.GetValues<Theme>()){ThemeManager.Apply(r,t);Check(r.Count==11,"theme "+t);}
        var shared=new ResourceDictionary();
        shared.MergedDictionaries.Add(new ResourceDictionary { Source=new Uri("/WpfKit.Core;component/Themes/Controls.xaml",UriKind.Relative) });
        var styleKeys=new[]{"Button","PrimaryButton","DangerButton","Input","Card","Led","Nav"};
        var brushKeys=new[]{"Background","Surface","Input","Text","Muted","Border","Accent","AccentText","Hover","Track","Danger"};
        foreach(Theme t in Enum.GetValues<Theme>()){
            ThemeManager.Apply(shared,t);
            foreach(var key in styleKeys)Check(shared["Kit.Style."+key] is Style,"style "+key+" / "+t);
            foreach(var key in brushKeys)Check(shared["Kit.Brush."+key] is System.Windows.Media.Brush,"brush "+key+" / "+t);
            var input=new System.Windows.Controls.TextBox{Style=(Style)shared["Kit.Style.Input"]};
            Check(input.Style.TargetType==typeof(System.Windows.Controls.TextBox),"input style type");
        }
        string dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
        try{var s=new JsonStore<State>(Path.Combine(dir,"state.json"));Check(s.Load(()=>new(1)).Count==1,"fallback");s.Save(new(42));Check(s.Load(()=>new(0)).Count==42,"persistence");s.Save(new(3));Check(s.Load(()=>new(0)).Count==3,"replace");Diagnostics.Append(Path.Combine(dir,"test.log"),"OK");Check(File.ReadAllText(Path.Combine(dir,"test.log")).Contains("OK"),"log");}
        finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }
    public sealed record State(int Count);
}