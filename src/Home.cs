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
    UniformGrid tabs;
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
    }
    bool CanLeave() {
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
        if(locked)return;
        if(blackout!=null && target=="Identify"){Go("Lighting");feedback.Text="Restore lighting before identifying an output.";return;}
        tab=target;RenderPage();
    }
    void Shell() {
        if(identification==null)identification=new Identification(connect);
        tabs=Put(page,new UniformGrid{Rows=1,Margin=new Thickness(0,0,0,16)});
        foreach(string name in new[]{"Home","Devices","Lighting","Identify","Import"}) {
            var b=Put(tabs,Btn(name,delegate{Go(name);},tab==name));
            b.Margin=new Thickness(2,0,2,0);
        }
        var bottom=Put(page,new DockPanel{Margin=new Thickness(0,10,0,0)},Dock.Bottom);
        status=Put(bottom,Label(dirty?"Saving…":"Saved locally",12,"Muted"),Dock.Right);
        Put(bottom,Label(connection,12,"Muted"));
        host=Put(page,new DockPanel());
        switch(tab) {
            case "Devices": Dashboard();break;
            case "Import": Discover();break;
            case "Identify": Outputs();break;
            case "Lighting": EditorPage();break;
            default: Home();break;
        }
    }
    void ShowBody(StackPanel body) {
        Put(host,Card(new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto},0));
    }
    async void RefreshDevices() {
        if(scanning || locked || pc==null)return;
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
        var hero=new DockPanel();
        var banner=Put(body,Card(hero,24));
        banner.Background=new LinearGradientBrush(Paint("#221B42").Color,Paint("#10121A").Color,0);
        var art=Put(hero,Scene(new Part{type="case",lighting=true},162),Dock.Right);
        art.Width=310;
        var copy=Put(hero,new StackPanel{VerticalAlignment=VerticalAlignment.Center});
        var eyebrow=Put(copy,Label("MY "+pc.type.ToUpperInvariant(),12,"Muted",true));eyebrow.Foreground=Paint("#BEB0FF");
        var headline=Put(copy,Label("Lighting overview",29,"Ink",true));headline.Foreground=Brushes.White;
        var summary=Put(copy,Label(pc.parts.Count+" components   /   "+outputs.Count+" outputs   /   "+pc.outputs.Count+" mapped",14));
        summary.Foreground=Paint("#DAD6E9");summary.Margin=new Thickness(0,6,0,17);
        var buttons=Put(copy,Row());
        Put(buttons,Btn("Open lighting",delegate{Go("Lighting");},true));
        Put(buttons,Btn("Refresh",RefreshDevices)).Margin=new Thickness(10,0,0,0);
        var quick=Put(body,new UniformGrid{Rows=1,Margin=new Thickness(0,14,0,14)});
        foreach(string dest in new[]{"Devices","Identify","Import"}) {
            var shortcut=Put(quick,Btn(dest=="Devices"?"Manage parts":dest=="Identify"?"Identify a light":"Scan or import",delegate{Go(dest);}));
            shortcut.Margin=new Thickness(3,0,3,0);shortcut.Background=B("Panel");
        }
        var summaryPanel=new StackPanel();
        Put(body,Card(summaryPanel,18));
        Put(summaryPanel,Label("Available lighting",18,"Ink",true));
        if(!Ready().Any())Note(summaryPanel,connection+"  Use Lighting for zone details.");
        foreach(var z in Ready()) {
            var line=Put(summaryPanel,new DockPanel{Margin=new Thickness(0,8,0,0)});
            var open=Put(line,Btn("Adjust  →",delegate{
                selectedKeys.Clear();selectedKeys.Add(z.Key);Go("Lighting");
            }),Dock.Right);open.Padding=new Thickness(12,6,12,6);
            var chip=Put(line,new Border{Width=18,Height=18,CornerRadius=new CornerRadius(9),
                Background=Paint(Frame.Hex(z.Colours[0])),BorderBrush=B("Muted"),BorderThickness=new Thickness(1),
                Margin=new Thickness(0,0,12,0)},Dock.Left);
            chip.ToolTip=Frame.Hex(z.Colours[0]);
            var desc=Put(line,new StackPanel());
            Put(desc,Label(Alias(z),14,"Ink",true));
            Put(desc,Label(z.Controller+"   /   "+z.Colours.Length+" LED"+(z.Colours.Length>1?"s":""),12,"Muted"));
        }
    }
}
