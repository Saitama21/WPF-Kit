using System.Windows;
using System.Windows.Media;
namespace WpfKit.Core;
public enum Theme { Graphite, Light, Industrial, Glass, Fluent, Material, Engineering, Minimal }
public static class ThemeManager
{
    private static readonly string[] Keys=["Kit.Brush.Background","Kit.Brush.Surface","Kit.Brush.Input","Kit.Brush.Text","Kit.Brush.Muted","Kit.Brush.Border","Kit.Brush.Accent","Kit.Brush.AccentText","Kit.Brush.Hover","Kit.Brush.Track","Kit.Brush.Danger"];
    private static readonly string[][] Palettes=[
        ["#10141B","#1C2430","#141B24","#F2F5FA","#A4B2C3","#344254","#70A9FF","#101722","#2C3B50","#344254","#F17A82"],
        ["#EDF1F6","#FFFFFF","#F8FAFD","#182434","#495A70","#C9D3E0","#245BCE","#FFFFFF","#DEE8F8","#D6DFEA","#B42334"],
        ["#080C0E","#192320","#09110D","#E0F3E7","#A6BCB0","#52645B","#76FF98","#06210F","#304339","#34413B","#FF847E"],
        ["#151C34","#273553","#1B2846","#F4F6FF","#B1BFE0","#54658A","#A9C3FF","#172646","#3A4C72","#394968","#FFA3B0"],
        ["#181A1F","#22252B","#141619","#F7F8FA","#BFC5CF","#464B56","#79B8FF","#102237","#333A46","#444B57","#FF8C92"],
        ["#FFF6FB","#FFFBFE","#F4EAF5","#261D28","#625467","#CAB8CC","#6C4782","#FFFFFF","#EEDDF2","#E5D6E7","#A62138"],
        ["#11171C","#1A252C","#101B22","#E4F2F8","#ABC3CF","#46616F","#77D9EA","#102930","#2A434E","#435D69","#FF8A86"],
        ["#F5F5F5","#FFFFFF","#FAFAFA","#171717","#555555","#C6C6C6","#303030","#FFFFFF","#EAEAEA","#CCCCCC","#AE2027"]
    ];
    public static void Apply(ResourceDictionary root,Theme theme)
    {
        ArgumentNullException.ThrowIfNull(root);
        if(!Enum.IsDefined(theme))throw new ArgumentOutOfRangeException(nameof(theme));
        for(int i=0;i<Keys.Length;i++){
            var brush=new SolidColorBrush((Color)ColorConverter.ConvertFromString(Palettes[(int)theme][i])!);
            brush.Freeze();root[Keys[i]]=brush;
        }
    }
}