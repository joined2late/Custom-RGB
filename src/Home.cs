using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

partial class Studio {
    string tab="Home";
    DockPanel host;
    StackPanel themes;
    StackPanel tabs;
    Button refreshButton;
    bool locked,scanning;
    string connection="Checking OpenRGB…";
    List<Output> outputs=new List<Output>();
    HashSet<string> selectedKeys=new HashSet<string>();
    Func<ZoneLink> connect=()=>new OpenRgb();
    Identification identification;
    Action stopTest;
    IEnumerable<Output> Ready() {
        return outputs.Where(z=>z.Ready && outputs.Count(x=>x.Key==z.Key)==1);
    }
    string Alias(Output z) {
        Mapping map;
        return pc.outputs.TryGetValue(z.Key,out map) && !String.IsNullOrWhiteSpace(map.name)?map.name:z.Name;
    }
    void LockNav(bool value) {
        locked=value;
        tabs.IsEnabled=themes.IsEnabled=!value;
        if(refreshButton!=null)refreshButton.IsEnabled=!value;
    }
    bool CanLeave() {
        if(playing!=null){closeAfterStop=true;playing.Cancel();return false;}
        if(playback!=null && playback.Original!=null && !stopping)
            return MessageBox.Show(this,"Restoration is unconfirmed. Exit without retrying?","Lighting",MessageBoxButton.YesNo,
                MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes;
        if(blackout!=null && !locked) {
            Go("Lighting");
            return MessageBox.Show(this,"Blackout is active. Exit without restoring the lights?","Lighting",
                MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes;
        }
        if(identification!=null && identification.Pending!=null && !identification.Busy && locked)
            return MessageBox.Show(this,"Restoration unconfirmed. Discard the saved colours and exit?","Lighting",MessageBoxButton.YesNo,
                MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes;
        if(locked || sending || pendingFrame!=null) {
            if(stopTest!=null)stopTest();
            return false;
        }
        return true;
    }
    void Go(string target) {
        if(playing!=null){nextTab=target;playing.Cancel();return;}
        if(locked)return;
        if(blackout!=null && target=="Identify"){Go("Lighting");feedback.Text="Restore lighting before identifying an output.";return;}
        tab=target;RenderPage();
    }
    void Shell() {
        if(identification==null)identification=new Identification(connect);
        var rail=new DockPanel();
        Put(page,new Border{Width=184,Padding=new Thickness(12,17,12,14),Background=B("Panel"),Child=rail},Dock.Left);
        var brand=Put(rail,Row());brand.Margin=new Thickness(6,0,0,22);
        Put(brand,Label("◈",29,"Ink",true)).Foreground=Spectrum();
        Put(brand,Label(" Custom-RGB",17,"Ink",true));
        var foot=Put(rail,new StackPanel(),Dock.Bottom);
        Put(foot,Label("APPEARANCE",10,"Muted",true)).Margin=new Thickness(6,0,0,6);
        themes=Put(foot,Row());
        foreach(string mode in new[]{"System","Light","Dark"}) {
            var btn=Put(themes,Btn(mode,delegate{theme=pc.theme=mode;SaveSoon();RenderPage();},mode==theme));
            btn.Padding=new Thickness(6,6,6,6);btn.FontSize=12;btn.Margin=new Thickness(1);
        }
        status=Put(foot,Label(dirty?"Saving…":"Saved locally",12,"Muted"));status.Margin=new Thickness(6,14,0,0);
        tabs=Put(rail,new StackPanel());
        string[] titles={"Home","Lighting","Effects","Devices","Identify","Import"};
        string[] display={"Home","Solid colour","Effects","My devices","Identify lights","Scan & import"};
        string[] icons={"\uE80F","\uE790","\uE945","\uE7F4","\uE706","\uE896"};
        for(int i=0;i<titles.Length;i++) {
            if(i==0 || i==3)Put(tabs,Label(i==0?"LIGHTING":"MY SETUP",11,"Muted",true)).Margin=new Thickness(9,i==0?2:21,0,8);
            string dest=titles[i];bool active=dest==tab;
            var b=Put(tabs,Btn("",delegate{Go(dest);},active));
            b.Padding=new Thickness(6,11,6,11);b.Margin=new Thickness(0,1,0,1);
            if(!active)b.Background=Brushes.Transparent;
            var contents=new StackPanel{Orientation=Orientation.Horizontal,Width=137};
            var icon=Put(contents,Label(icons[i],17));icon.FontFamily=new FontFamily("Segoe MDL2 Assets");icon.Width=29;
            var caption=Put(contents,Label(display[i],14,"Ink",active));
            if(active)icon.Foreground=caption.Foreground=Brushes.White;
            b.Content=contents;NameControl(b,display[i]);
        }
        var main=Put(page,new DockPanel{Margin=new Thickness(22,18,22,20)});
        var heading=Put(main,new DockPanel{Margin=new Thickness(0,0,0,16)});
        var refresh=refreshButton=Put(heading,Btn("Refresh",RefreshDevices),Dock.Right);
        refresh.IsEnabled=!scanning;refresh.Padding=new Thickness(11,6,11,6);
        var badge=Put(heading,Label(scanning?"Connecting…":outputs.Count>0?"●  OpenRGB connected":"○  OpenRGB offline",12,"Muted",true),Dock.Right);
        badge.ToolTip=connection;badge.Margin=new Thickness(0,0,12,0);
        if(outputs.Count>0)badge.Foreground=Paint(B("Base").ToString()=="#FF101116"?"#55DCAB":"#087254");
        Put(heading,Label(display[Array.IndexOf(titles,tab)],25,"Ink",true));
        host=Put(main,new DockPanel());
        if(blackout!=null && tab!="Lighting") {
            Put(host,Btn("Blackout is active   ·   Return to Restore all",delegate{Go("Lighting");},true)).Margin=new Thickness(0,0,0,8);
        }
        switch(tab) {
            case "Devices": Dashboard();break;
            case "Import": Discover();break;
            case "Identify": Outputs();break;
            case "Lighting": EditorPage();break;
            case "Effects": EffectsPage();break;
            default: Home();break;
        }
    }
    void ShowBody(StackPanel body) {
        Put(host,Card(new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto},0));
    }
    async void RefreshDevices() {
        if(scanning || locked || playing!=null || pc==null)return;
        scanning=true;LockNav(true);
        try {
            outputs=await Task.Run(()=>{using(var sdk=connect())return sdk.List();});
            connection="OpenRGB connected   ·   "+Ready().Count()+" of "+outputs.Count+" outputs available";
        } catch(Exception) {
            outputs.Clear();connection="Offline   ·   Start the OpenRGB SDK server on localhost:6742, then refresh.";
        } finally {scanning=false;LockNav(false);RenderPage();}
    }
    void Home() {
        var body=new StackPanel();
        Put(host,new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        var hero=new Grid();
        var banner=Put(body,Card(hero,0));
        banner.Background=new LinearGradientBrush(Paint("#211946").Color,Paint("#101020").Color,0);
        var canvas=new Canvas{Width=450,Height=176,ClipToBounds=true};
        for(int i=0;i<32;i++) {
            var path=new PathFigure{StartPoint=new Point(0,142+i*2)};
            path.Segments.Add(new BezierSegment(new Point(185,170-i*5),new Point(205,-92+i*11),new Point(450,30+i*4),true));
            var wave=new System.Windows.Shapes.Path{Data=new PathGeometry(new[]{path}),Stroke=Spectrum(),StrokeThickness=1.65,Opacity=.45+.5*Math.Sin(i*.08)};
            canvas.Children.Add(wave);
        }
        Put(hero,new Viewbox{Child=canvas,HorizontalAlignment=HorizontalAlignment.Right,Width=420,Height=170});
        var copy=Put(hero,new StackPanel{Margin=new Thickness(22,18,10,18)});
        Put(copy,Label("MY "+pc.type.ToUpperInvariant()+"    /    "+pc.parts.Count+" PARTS",11,"Muted",true)).Foreground=Paint("#C3B8FF");
        var headline=Put(copy,Label("Choose your lighting",26,"Ink",true));headline.Foreground=Brushes.White;headline.Margin=new Thickness(0,5,0,4);
        Put(copy,Label(Ready().Count()+" available lights   ·   "+outputs.Count+" detected outputs",14)).Foreground=Paint("#DEDCEF");
        var buttons=Put(copy,Row());buttons.Margin=new Thickness(0,16,0,0);
        Put(buttons,Btn("Solid colour",delegate{Go("Lighting");},true));
        var fx=Put(buttons,Btn("Browse effects",delegate{Go("Effects");}));
        fx.Margin=new Thickness(9,0,0,0);fx.Foreground=Brushes.White;fx.Background=Paint("#42376B");
        var lights=Put(body,new DockPanel{Margin=new Thickness(0,15,0,10)});
        var identify=Put(lights,Btn("Which light is which?",delegate{Go("Identify");}),Dock.Right);
        identify.Padding=new Thickness(8,5,8,5);
        Put(lights,Label("Your lights",18,"Ink",true));
        if(!Ready().Any()) {
            var help=new StackPanel();Put(body,Card(help,14));
            Note(help,outputs.Count>0?"No available lights. Check Direct mode and LED counts in OpenRGB.":"Start the OpenRGB SDK server on port 6742 and press Refresh. You can still preview effects.");
        } else {
            var tiles=Put(body,new UniformGrid{Columns=3});
            foreach(var z in Ready()) {
                var tile=Put(tiles,Btn("",delegate{selectedKeys.Clear();selectedKeys.Add(z.Key);Go("Lighting");}));
                tile.Background=B("Panel");tile.Padding=new Thickness(9,10,9,10);tile.Margin=new Thickness(0,0,7,6);
                var stack=new StackPanel{Width=174};
                var line=Put(stack,new DockPanel());
                Put(line,new Border{CornerRadius=new CornerRadius(10),Width=18,Height=18,BorderBrush=B("Muted"),BorderThickness=new Thickness(1),
                    Background=Paint(Frame.Hex(z.Colours[0])),Margin=new Thickness(0,0,8,0)},Dock.Left);
                Put(line,Label(Alias(z),15,"Ink",true));
                Put(stack,Label(z.Controller,11,"Muted")).Margin=new Thickness(0,5,0,5);
                Put(stack,Label("Change colour  →",13,"Ink",true));
                tile.Content=stack;tile.ToolTip=z.ToString();NameControl(tile,"Change "+Alias(z));
            }
        }
        Put(body,Label("Try an effect",18,"Ink",true)).Margin=new Thickness(0,10,0,10);
        Gallery(body);
        Note(body,"Select an effect to preview it. Your lights stay unchanged until you press Play.");
    }
}
