using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

partial class Studio {
    SolidColorBrush glow;
    static LinearGradientBrush Spectrum() {
        var b=new LinearGradientBrush();
        b.GradientStops.Add(new GradientStop(Paint("#14DBDB").Color,0));
        b.GradientStops.Add(new GradientStop(Paint("#8554FB").Color,.5));
        b.GradientStops.Add(new GradientStop(Paint("#FF6292").Color,1));
        return b;
    }
    static void Pulse(SolidColorBrush target) {
        var pulse=new DoubleAnimation(.15,1,new Duration(TimeSpan.FromSeconds(.75))) {
            AutoReverse=true,RepeatBehavior=new RepeatBehavior(2),FillBehavior=FillBehavior.Stop
        };
        var blue=Paint("#2080FF").Color;
        target.BeginAnimation(SolidColorBrush.ColorProperty,new ColorAnimation(blue,blue,TimeSpan.FromSeconds(3)){FillBehavior=FillBehavior.Stop});
        target.BeginAnimation(Brush.OpacityProperty,pulse);
    }
    static void Shape(Canvas c,Shape s,double x,double y,double w,double h,Brush b) {
        s.Width=w;s.Height=h;s.Fill=b; Canvas.SetLeft(s,x);Canvas.SetTop(s,y);c.Children.Add(s);
    }
    static void Box(Canvas c,double x,double y,double w,double h,Brush b,double r=4) {
        Shape(c,new Rectangle{RadiusX=r,RadiusY=r},x,y,w,h,b);
    }
    static void Fan(Canvas c,double x,double y,double r,Brush rim) {
        Shape(c,new Ellipse(),x-r,y-r,2*r,2*r,rim);
        Shape(c,new Ellipse(),x-r+3,y-r+3,2*r-6,2*r-6,Paint("#10121B"));
        for(int i=0;i<9;i++)
            Shape(c,new Ellipse{RenderTransform=new RotateTransform(i*40,0,r*.84)},x,y-r*.84,r*.36,r*.85,Paint("#343947"));
        Shape(c,new Ellipse(),x-r*.27,y-r*.27,r*.54,r*.54,Paint("#555B6C"));
    }
    Border Scene(Part p,double height) {
        var c=new Canvas{Width=440,Height=210};
        var edge=Paint("#525869"); var body=Paint("#242835");var black=Paint("#10121A");
        glow=Paint(p.lighting?p.hex:"#555B69"); glow.Opacity=p.lighting?p.brightness/100.0:1;
        var halo=new RadialGradientBrush(glow.Color,Colors.Transparent);
        halo.Opacity=glow.Opacity*.25;
        if(p.lighting) {
            System.Windows.Data.BindingOperations.SetBinding(halo.GradientStops[0],GradientStop.ColorProperty,
                new System.Windows.Data.Binding("Color"){Source=glow});
            glow.Changed+=delegate{halo.Opacity=glow.Opacity*.25;};
        }
        var backdrop=new Grid{Background=black};
        backdrop.Children.Add(new Border{Background=halo});
        backdrop.Children.Add(new Viewbox{Child=c,Margin=new Thickness(8)});
        switch(p.type) {
            case "case":
                Box(c,112,16,216,176,edge,8); Box(c,114,18,212,172,body,7);
                Box(c,122,26,165,125,black); Box(c,130,35,99,80,body);
                Fan(c,158,67,21,edge); Box(c,192,46,5,43,edge);Box(c,202,46,5,43,edge);
                Box(c,129,100,115,26,edge);Box(c,135,105,103,16,body);
                for(int i=0;i<3;i++) Fan(c,265,48+i*40,18,edge);
                Box(c,123,155,164,4,glow); Box(c,294,23,4,157,glow);
                for(int i=0;i<5;i++) Box(c,304+i*4,32,2,143,black);
                Box(c,125,192,24,6,edge); Box(c,290,192,24,6,edge);
                break;
            case "gpu":
                Box(c,57,45,326,120,edge,12);Box(c,60,48,320,114,body,10);
                for(int i=0;i<3;i++) Fan(c,116+104*i,105,48,glow);
                Box(c,90,165,105,6,Paint("#DEAE6D"));break;
            case "memory":
                Box(c,48,68,344,75,edge);Box(c,51,71,338,69,body);Box(c,50,60,340,13,glow);
                for(int i=0;i<32;i++) Box(c,61+i*10,143,7,6,Paint("#DEAE6D"));
                for(int i=0;i<12;i++) Box(c,85+i*24,82,8,46,black);
                break;
            case "fan": Box(c,137,22,166,166,body,12);Fan(c,220,105,78,glow);break;
            case "keyboard":
                Box(c,47,45,346,120,body,10);
                for(int i=0;i<5;i++) for(int j=0;j<15;j++) {
                    Box(c,57+j*22,52+i*22,18,18,glow);Box(c,58+j*22,53+i*22,16,16,black);
                }break;
            case "mouse":
                Box(c,169,15,102,180,glow,50);Box(c,172,18,96,171,body,48);
                Box(c,218,18,4,68,black);Box(c,213,39,14,30,glow,6);break;
            case "monitor": case "laptop":
                Box(c,85,20,270,157,edge);Box(c,91,26,258,145,black);
                Box(c,95,164,250,4,glow);Box(c,210,177,20,13,body);Box(c,166,190,108,5,edge);break;
            case "strip": case "mousepad":
                Box(c,52,42,336,126,glow,12);Box(c,56,46,328,118,body,9);break;
            default:
                Box(c,145,30,150,150,edge,18);Box(c,148,33,144,144,body,16);
                Shape(c,new Ellipse(),163,48,114,114,glow);
                Shape(c,new Ellipse(),170,55,100,100,black);
                var mark=Label("◈",46,"Ink",true);mark.Foreground=glow;mark.TextAlignment=TextAlignment.Center;
                mark.Width=100; Canvas.SetLeft(mark,170);Canvas.SetTop(mark,71);c.Children.Add(mark);break;
        }
        return new Border{Background=black,CornerRadius=new CornerRadius(12),Padding=new Thickness(8),Child=backdrop,Height=height};
    }
}
