using System.Windows;
using System.Windows.Media;
namespace WpfKit.Core;
public enum Theme { Graphite, Light, Industrial, Glass }
public static class ThemeManager
{
    private static readonly string[] Keys=["Kit.Brush.Background","Kit.Brush.Surface","Kit.Brush.Input","Kit.Brush.Text","Kit.Brush.Muted","Kit.Brush.Border","Kit.Brush.Accent","Kit.Brush.AccentText","Kit.Brush.Hover","Kit.Brush.Track","Kit.Brush.Danger"];
    private static readonly string[][] Palettes=[
        ["#10141B","#1C2430","#141B24","#F2F5FA","#A4B2C3","#344254","#70A9FF","#101722","#2C3B50","#344254","#F17A82"],
        ["#EDF1F6","#FFFFFF","#F8FAFD","#182434","#495A70","#C9D3E0","#245BCE","#FFFFFF","#DEE8F8","#D6DFEA","#B42334"],
        ["#080C0E","#192320","#09110D","#E0F3E7","#A6BCB0","#52645B","#76FF98","#06210F","#304339","#34413B","#FF847E"],
        ["#151C34","#273553","#1B2846","#F4F6FF","#B1BFE0","#54658A","#A9C3FF","#172646","#3A4C72","#394968","#FFA3B0"]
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