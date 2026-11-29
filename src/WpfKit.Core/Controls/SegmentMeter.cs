using System.Windows;
using System.Windows.Media;
namespace WpfKit.Core.Controls;
public sealed class SegmentMeter : FrameworkElement
{
    public static readonly DependencyProperty ValueProperty=DependencyProperty.Register(nameof(Value),typeof(double),typeof(SegmentMeter),new FrameworkPropertyMetadata(0d,FrameworkPropertyMetadataOptions.AffectsRender,null,(_,v)=>Normalize((double)v)));
    public static readonly DependencyProperty SegmentsProperty=DependencyProperty.Register(nameof(Segments),typeof(int),typeof(SegmentMeter),new FrameworkPropertyMetadata(32,FrameworkPropertyMetadataOptions.AffectsRender,null,(_,v)=>Math.Clamp((int)v,1,120)));
    public static readonly DependencyProperty RingProperty=DependencyProperty.Register(nameof(Ring),typeof(bool),typeof(SegmentMeter),new FrameworkPropertyMetadata(true,FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty ActiveBrushProperty=DependencyProperty.Register(nameof(ActiveBrush),typeof(Brush),typeof(SegmentMeter),new FrameworkPropertyMetadata(Brushes.LimeGreen,FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty TrackBrushProperty=DependencyProperty.Register(nameof(TrackBrush),typeof(Brush),typeof(SegmentMeter),new FrameworkPropertyMetadata(Brushes.DimGray,FrameworkPropertyMetadataOptions.AffectsRender));
    public double Value {get=>(double)GetValue(ValueProperty);set=>SetValue(ValueProperty,value);}
    public int Segments {get=>(int)GetValue(SegmentsProperty);set=>SetValue(SegmentsProperty,value);}
    public bool Ring {get=>(bool)GetValue(RingProperty);set=>SetValue(RingProperty,value);}
    public Brush ActiveBrush {get=>(Brush)GetValue(ActiveBrushProperty);set=>SetValue(ActiveBrushProperty,value);}
    public Brush TrackBrush {get=>(Brush)GetValue(TrackBrushProperty);set=>SetValue(TrackBrushProperty,value);}
    public static double Normalize(double value)=>double.IsNaN(value)?0:Math.Clamp(value,0,100);
    public int Filled => (int)Math.Floor(Value*Segments/100+.5);
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        double w=ActualWidth,h=ActualHeight;
        if(w<=0||h<=0)return;
        for(int i=0;i<Segments;i++)
        {
            var brush=i<Filled?ActiveBrush:TrackBrush;
            if(!Ring){
                double step=w/Segments,gap=Math.Min(3,step*.22);
                dc.DrawRoundedRectangle(brush,null,new Rect(i*step+gap/2,0,step-gap,h),2,2);
            }else{
                double r=Math.Min(w,h)/2,outer=r*.95,inner=r*.76,step=360.0/Segments,gap=Math.Min(2,step*.2);
                Point P(double rad,double a)=>new(w/2+rad*Math.Cos(a*Math.PI/180),h/2+rad*Math.Sin(a*Math.PI/180));
                double a=-90+i*step+gap/2,b=a+step-gap;
                var geometry=new StreamGeometry();
                using(var g=geometry.Open()){
                    g.BeginFigure(P(outer,a),true,true);
                    g.ArcTo(P(outer,b),new Size(outer,outer),0,b-a>180,SweepDirection.Clockwise,true,false);
                    g.LineTo(P(inner,b),true,false);
                    g.ArcTo(P(inner,a),new Size(inner,inner),0,b-a>180,SweepDirection.Counterclockwise,true,false);
                }
                geometry.Freeze();dc.DrawGeometry(brush,null,geometry);
            }
        }
    }
}