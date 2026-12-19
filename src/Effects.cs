using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

partial class Studio {
    volatile Animation animation=new Animation();
    DispatcherTimer previewTimer;
    Playback playback;
    CancellationTokenSource playing;
    bool stopping,closeAfterStop;
    string nextTab;
    Button play;
    void Gallery(Panel body) {
        var tiles=Put(body,new UniformGrid{Rows=1});
        for(int i=0;i<Animation.Names.Length;i++) {
            int index=i;
            var button=Put(tiles,Btn("",delegate{
                animation=new Animation{Kind=index,Speed=animation.Speed,Reverse=animation.Reverse,
                    A=animation.A,B=animation.B,Brightness=animation.Brightness};
                Go("Effects");
            },tab=="Effects" && animation.Kind==i));
            button.Padding=new Thickness(5);button.Margin=new Thickness(0,0,5,0);
            if(tab!="Effects" || animation.Kind!=i)button.Background=B("Panel");
            var tile=new StackPanel{Width=104};
            var art=Put(tile,new UniformGrid{Rows=1,Height=tab=="Effects"?36:58,Background=Paint("#11101F")});
            var demo=new Animation{Kind=i,Brightness=100};
            for(int j=0;j<16;j++) {
                double x=j/16.0;
                var rgb=demo.Pixel(x,i==1?x:.15);
                Put(art,new Border{CornerRadius=new CornerRadius(3),Background=Paint(Frame.Hex(rgb)),
                    Margin=new Thickness(.7,3+Math.Abs(8-j)*.85,.7,3+Math.Abs(8-j)*.85)});
            }
            var title=Put(tile,Label(Animation.Names[i],13,"Ink",true));
            title.TextAlignment=TextAlignment.Center;title.Margin=new Thickness(0,5,0,1);
            if(tab=="Effects" && animation.Kind==i)title.Foreground=Brushes.White;
            button.Content=tile;NameControl(button,Animation.Names[i]);
        }
    }

    void EffectsPage() {
        var pageBody=new StackPanel();
        Put(host,new ScrollViewer{Content=pageBody,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        Gallery(pageBody);
        var content=Put(pageBody,new DockPanel{Margin=new Thickness(0,12,0,0)});
        var targets=new StackPanel();
        var left=Put(content,Card(targets,14),Dock.Left);left.Width=212;left.Margin=new Thickness(0,0,12,0);
        Put(targets,Label("Play on",17,"Ink",true));
        Note(targets,"Check the lights you want to animate together.");
        var chosen=new StackPanel();Put(targets,chosen);
        var panel=new StackPanel();Put(content,Card(panel,16));
        var heading=Put(panel,new DockPanel());
        play=Put(heading,Btn("Play on PC",delegate{if(locked && playback!=null && playback.Original!=null)RetryEffect();else ToggleEffect();},true),Dock.Right);
        Put(heading,Label(Animation.Names[animation.Kind],19,"Ink",true));
        var strip=Put(panel,new UniformGrid{Rows=1,Height=62,Background=Paint("#12121B"),Margin=new Thickness(0,12,0,8)});
        var pixels=new SolidColorBrush[32];
        for(int i=0;i<pixels.Length;i++){
            pixels[i]=new SolidColorBrush();
            Put(strip,new Border{Background=pixels[i],CornerRadius=new CornerRadius(4),Margin=new Thickness(1,10,1,10)});
        }
        double phase=0;
        Action draw=delegate{
            for(int i=0;i<pixels.Length;i++) {
                uint v=animation.Pixel(i/32.0,phase);
                pixels[i].Color=Color.FromRgb((byte)v,(byte)(v>>8),(byte)(v>>16));
            }
        };
        draw();
        previewTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(50)};
        previewTimer.Tick+=delegate{if(WindowState!=WindowState.Minimized){phase+=.0125*animation.Speed;draw();}};
        previewTimer.Start();
        feedback=Note(panel,"");
        selectedKeys.IntersectWith(Ready().Select(x=>x.Key));
        Action update=delegate{
            play.IsEnabled=Selection().Any() && blackout==null;
            feedback.Text=blackout!=null?"Restore blackout before playback.":!Ready().Any()?"Preview only. Connect OpenRGB and refresh.":
                Selection().Count==0?"Preview only. Choose a light on the left.":"Preview only. Play will change "+Selection().Count+(Selection().Count==1?" light.":" lights.");
        };
        foreach(var zone in Ready()) {
            var box=Put(chosen,new CheckBox{Content=Alias(zone),ToolTip=zone.ToString(),Foreground=B("Ink"),
                IsChecked=selectedKeys.Contains(zone.Key),Margin=new Thickness(0,6,0,6)});
            box.Click+=delegate{if(box.IsChecked==true)selectedKeys.Add(zone.Key);else selectedKeys.Remove(zone.Key);update();};
        }
        if(!Ready().Any())Note(chosen,"No Direct outputs found. Start OpenRGB’s SDK server on port 6742.");
        update();
        var speed=Put(panel,new Slider{Minimum=.25,Maximum=3,Value=animation.Speed,TickFrequency=.25,IsSnapToTickEnabled=true});
        var speedText=Put(panel,Label("",13,"Muted",true));
        var brightness=Put(panel,new Slider{Maximum=100,Value=animation.Brightness,TickFrequency=1,IsSnapToTickEnabled=true,Margin=new Thickness(0,14,0,0)});
        var brightText=Put(panel,Label("",13,"Muted",true));
        NameControl(speed,"Animation speed");NameControl(brightness,"Effect brightness");
        var reverse=Put(panel,new CheckBox{Content="Reverse direction",IsChecked=animation.Reverse,Foreground=B("Ink"),
            Margin=new Thickness(0,12,0,8),Visibility=animation.Kind==1?Visibility.Collapsed:Visibility.Visible});
        uint a=animation.A,b=animation.B;
        Action change=delegate{
            animation=new Animation{Kind=animation.Kind,Speed=speed.Value,Brightness=(int)brightness.Value,Reverse=reverse.IsChecked==true,A=a,B=b};
            speedText.Text="Speed   "+speed.Value.ToString("0.##")+"×";brightText.Text="Brightness   "+animation.Brightness+"%";
            draw();
        };
        change();speed.ValueChanged+=delegate{change();};brightness.ValueChanged+=delegate{change();};reverse.Click+=delegate{change();};
        for(int i=0;i<(animation.Kind==0?0:animation.Kind==1?1:2);i++) {
            bool first=i==0;
            var line=Put(panel,Row());
            var title=Put(line,Label(first?"Colour 1":"Colour 2",12,"Muted"));title.Width=62;
            var dot=Put(line,new Border{Width=20,Height=20,Margin=new Thickness(0,0,10,0),CornerRadius=new CornerRadius(10),Background=Paint(Frame.Hex(first?a:b))});
            foreach(string hex in new[]{"#FF4164","#FF963D","#FFDF59","#35E991","#22CFFF","#486AFF","#8C56FF","#FF65CB","#FFFFFF"}) {
                var sw=Put(line,Btn("",delegate{
                    if(first)a=Frame.Colour(hex,100);else b=Frame.Colour(hex,100);
                    dot.Background=Paint(hex);change();
                }));
                sw.Background=Paint(hex);sw.Width=sw.Height=22;sw.Padding=new Thickness(0);sw.Margin=new Thickness(2,4,2,4);NameControl(sw,hex);
            }
        }
        effectTargets=chosen;
        effectGallery=(UniformGrid)pageBody.Children[0];
    }
    StackPanel effectTargets;
    UniformGrid effectGallery;
    async void ToggleEffect() {
        if(stopping)return;
        if(playing!=null){playing.Cancel();return;}
        if(locked || blackout!=null || !Selection().Any())return;
        playback=new Playback(connect);
        var targets=Selection();
        playing=new CancellationTokenSource();
        refreshButton.IsEnabled=themes.IsEnabled=effectTargets.IsEnabled=effectGallery.IsEnabled=false;
        play.Content="Stop & restore";
        feedback.Text="Playing on "+String.Join(", ",targets.Select(Alias))+". Leaving Effects stops playback.";
        try {
            outputs=await Task.Run(()=>playback.Run(targets,()=>animation,playing.Token));
            feedback.Text="Stopped. Original colours restored.";
        } catch(Exception ex) {
            feedback.Text=ex.Message;
        } finally {
            playing.Dispose();playing=null;
            if(playback.Original!=null) {
                nextTab=null;closeAfterStop=false;
                feedback.Text="Restoration unconfirmed. Reconnect OpenRGB and retry.";
                play.Content="Retry restore";LockNav(true);
            } else FinishEffect();
        }
    }
    async void RetryEffect() {
        if(stopping)return;
        stopping=true;
        try {outputs=await Task.Run(()=>playback.Restore());feedback.Text="Colours restored.";FinishEffect();}
        catch(Exception ex){feedback.Text="Restoration unconfirmed. "+ex.Message;}
        finally {stopping=false;}
    }
    void FinishEffect() {
        LockNav(false);effectTargets.IsEnabled=effectGallery.IsEnabled=true;
        play.Content="Play on PC";
        string dest=nextTab;nextTab=null;
        if(closeAfterStop){closeAfterStop=false;Close();}
        else if(dest!=null)Go(dest);
    }
}
