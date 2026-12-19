using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Markup;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Automation;
using System.Windows.Threading;
using Microsoft.Win32;

partial class Studio : Window {
    Inventory pc;
    string file;
    string theme = "System";
    Part current;
    DockPanel page, workspace;
    StackPanel detail;
    ListBox list;
    DispatcherTimer delay = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
    bool dirty;
    TextBlock status;
    static string[] kinds = {"case","cooler","cpu","fan","gpu","keyboard","laptop","memory","monitor","motherboard","mouse","mousepad","psu","storage","strip","other"};
    static string Kind(string s) {
        switch(s) {
            case "gpu": return "Graphics card";
            case "cpu": return "Processor";
            case "psu": return "Power supply";
            case "strip": return "LED strip";
            default: return Char.ToUpper(s[0])+s.Substring(1);
        }
    }
    static SolidColorBrush Paint(string hex) {
        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
    }
    Brush B(string name) { return (Brush)Resources[name]; }
    static T Put<T>(Panel parent, T child, Dock dock = Dock.Top) where T : UIElement {
        DockPanel.SetDock(child,dock);
        parent.Children.Add(child);
        return child;
    }
    static StackPanel Row() { return new StackPanel { Orientation=Orientation.Horizontal }; }
    TextBlock Label(string text, double size=14, string color="Ink", bool bold=false) {
        return new TextBlock {Text=text, FontSize=size, Foreground=B(color),
            FontWeight=bold ? FontWeights.SemiBold : FontWeights.Normal,
            VerticalAlignment=VerticalAlignment.Center, TextTrimming=TextTrimming.CharacterEllipsis};
    }
    Button Btn(string text, Action action, bool primary=false) {
        var b = new Button { Content=text, FontWeight=FontWeights.SemiBold };
        if(primary) { b.Background=B("Accent"); b.Foreground=Brushes.White; }
        b.Click += delegate { action(); };
        return b;
    }
    static void NameControl(FrameworkElement e, string s) { AutomationProperties.SetName(e,s); }
    Border Card(UIElement content, double padding=22) {
        return new Border { Background=B("Panel"), CornerRadius=new CornerRadius(14),
            Padding=new Thickness(padding), Child=content };
    }
    void SaveSoon() {
        dirty=true;
        if(status!=null) status.Text="Saving…";
        delay.Stop(); delay.Start();
    }
    bool Flush() {
        delay.Stop();
        if(!dirty) return true;
        try { pc.Save(file); dirty=false; if(status!=null) status.Text="Saved locally"; return true; }
        catch(Exception ex) {
            MessageBox.Show("Could not save your setup. Check write access and try again.\n"+ex.Message);
            return false;
        }
    }
    public Studio(string path) {
        file=path;
        Title="Custom-RGB   ·   v0.3";
        Icon=new DrawingImage(new GeometryDrawing(Spectrum(),null,
            Geometry.Parse("M16,0 L32,16 16,32 0,16 Z M16,6 L26,16 16,26 6,16 Z M16,10 L22,16 16,22 10,16 Z")));
        Width=1080; Height=760; MinWidth=840; MinHeight=590;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        FontFamily=new FontFamily("Segoe UI"); FontSize=14; UseLayoutRounding=true;
        Resources=(ResourceDictionary)XamlReader.Load(Inventory.Asset("styles"));
        if(File.Exists(path)) {pc=Inventory.Load(path); theme=pc.theme;}
        delay.Tick+=delegate {Flush();};
        Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e){e.Cancel=!Flush();};
        RenderPage();
    }
    void RenderPage() {
        bool dark=theme=="Dark" || (theme=="System" && 0.Equals(Registry.GetValue(
            @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1)));
        string[] keys={"Base","Panel","Ink","Muted","Soft","Tint","Accent"};
        var colours=dark ? new[]{"#101116","#1A1C24","#F5F5FB","#ADB2C6","#282B37","#342B54","#7041DD"}
                         : new[]{"#F1F3F8","#FFFFFF","#191B29","#596078","#ECEEF5","#EDE8FF","#6333CF"};
        for(int i=0;i<keys.Length;i++) Resources[keys[i]]=Paint(colours[i]);
        Background=B("Base"); Foreground=B("Ink");
        Content=page=new DockPanel{Margin=new Thickness(24,16,24,24),Background=Background};
        var top=Put(page,new DockPanel{Margin=new Thickness(0,0,0,18)});
        var logo=Put(top,Label("◈",32,"Ink",true),Dock.Left);
        logo.Foreground=Spectrum();
        Put(top,Label("  Custom-RGB",21,"Ink",true),Dock.Left);
        var modes=Put(top,Row(),Dock.Right);
        foreach(string m in new[]{"System","Light","Dark"}) {
            var button=Put(modes,Btn(m,delegate{
                theme=m;
                if(pc!=null) {pc.theme=m; SaveSoon();}
                RenderPage();
            },m==theme));
            button.Padding=new Thickness(12,6,12,6); button.Margin=new Thickness(4,0,0,0);
        }
        Put(top,Label("      PREVIEW   /   0.3",11,"Muted",true));
        if(pc==null) Setup(); else Dashboard();
    }
    void Setup() {
        var stack=new StackPanel();
        var card=Put(page,Card(stack,32)); card.MaxWidth=590; card.VerticalAlignment=VerticalAlignment.Center;
        Put(stack,Scene(new Part{type="case",lighting=true},132));
        Put(stack,Label("Set up your computer",28,"Ink",true)).Margin=new Thickness(0,18,0,6);
        Put(stack,Label("Preview lighting offline. No hardware will be changed.",15,"Muted"));
        Put(stack,Btn("Explore the reference PC   →",delegate{Start(Inventory.Reference());},true)).Margin=new Thickness(0,22,0,6);
        Put(stack,Label("15 parts  ·  Dark Base Pro 901  /  Silent Loop 3  /  RTX 5080",13,"Muted")).HorizontalAlignment=HorizontalAlignment.Center;
        Put(stack,Label("Or start with an empty setup",14,"Ink",true)).Margin=new Thickness(0,22,0,10);
        var options=Put(stack,new UniformGrid{Rows=1});
        foreach(string kind in new[]{"desktop","laptop"}) {
            Put(options,Btn(Kind(kind),delegate{Start(new Inventory{type=kind});})).Margin=
                kind=="desktop"?new Thickness(0,0,5,0):new Thickness(5,0,0,0);
        }
    }
    void Start(Inventory profile) {
        pc=profile; pc.theme=theme; current=null; SaveSoon(); RenderPage();
    }
    void Dashboard() {
        if(!pc.parts.Contains(current)) current=pc.parts.FirstOrDefault(x=>x.type=="case") ?? pc.parts.FirstOrDefault();
        var bottom=Put(page,new DockPanel{Margin=new Thickness(0,12,0,0)},Dock.Bottom);
        status=Put(bottom,Label(dirty?"Saving…":"Saved locally",12,"Muted"),Dock.Right);
        Put(bottom,Label("Colours preview here   ·   Use Lighting outputs for physical tests",12,"Muted"));
        workspace=Put(page,new DockPanel());
        var left=new DockPanel();
        var side=Put(workspace,Card(left,14),Dock.Left); side.Width=300; side.Margin=new Thickness(0,0,18,0);
        var title=Put(left,new DockPanel{Margin=new Thickness(6,2,4,10)});
        var change=Put(title,Btn("Switch",delegate{
            pc.type=pc.type=="desktop"?"laptop":"desktop"; SaveSoon(); RenderPage();
        }),Dock.Right);
        change.ToolTip="Switch desktop / laptop and keep all parts"; change.Padding=new Thickness(8,5,8,5);
        Put(title,Label(Kind(pc.type)+"  ·  "+pc.parts.Count,18,"Ink",true));
        Put(left,Btn("+   Add component",delegate{Edit(null);},true),Dock.Bottom).Margin=new Thickness(0,10,0,0);
        var tools=Put(left,new UniformGrid{Rows=1},Dock.Bottom);tools.Margin=new Thickness(0,8,0,0);
        Put(tools,Btn("Scan or import",Discover)).Padding=new Thickness(3,9,3,9);
        Put(tools,Btn("Lighting outputs",Outputs)).Padding=new Thickness(3,9,3,9);
        list=Put(left,new ListBox{Background=Brushes.Transparent, BorderThickness=new Thickness(0)});
        NameControl(list,"Components");
        ScrollViewer.SetHorizontalScrollBarVisibility(list,ScrollBarVisibility.Disabled);
        foreach(var p in pc.parts.OrderByDescending(x=>x.lighting)) {
            var item=new DockPanel();
            var dot=Put(item,Label(p.lighting?"●":"○",18,"Muted"),Dock.Left);
            dot.ToolTip=p.lighting?"Lighting preview enabled":"No lighting preview";
            dot.Width=26; if(p.lighting) dot.Foreground=Paint(p.hex);
            var desc=Put(item,new StackPanel());
            var group=pc.parts.Where(x=>x.type==p.type).ToList();
            string kind=Kind(p.type)+(group.Count>1?" "+(group.IndexOf(p)+1):"");
            Put(desc,Label(kind,14,"Ink",true)); Put(desc,Label(p.model,12,"Muted"));
            var entry=new ListBoxItem{Content=item,Tag=p,ToolTip=p.model};
            NameControl(entry,kind+" "+p.model); list.Items.Add(entry);
            if(p==current) list.SelectedItem=entry;
        }
        detail=new StackPanel();
        Put(workspace,Card(new ScrollViewer{Content=detail,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}));
        list.SelectionChanged+=delegate {
            if(list.SelectedItem==null) return;
            current=(Part)((ListBoxItem)list.SelectedItem).Tag; Inspect();
        };
        if(current!=null) list.ScrollIntoView(list.SelectedItem);
        Inspect();
    }
    void Inspect() {
        detail.Children.Clear();
        var p=current;
        if(p==null) {
            Put(detail,Label("Add your first component",24,"Ink",true));
            Put(detail,Label("Choose a component type and give it a name.",14,"Muted"));
            return;
        }
        var head=Put(detail,new DockPanel());
        Put(head,Btn("Edit",delegate{Edit(p);}),Dock.Right);
        Put(head,Label(Kind(p.type).ToUpperInvariant(),12,"Muted",true));
        var name=Put(detail,Label(p.model,23,"Ink",true));
        name.TextWrapping=TextWrapping.Wrap; name.Margin=new Thickness(0,2,0,16);
        foreach(var map in pc.outputs.Values.Where(m=>m.parts.Contains(p.id)))
            Note(detail,"Linked output  ·  "+(String.IsNullOrWhiteSpace(map.name)?"Unnamed":map.name)+"  ·  "+map.parts.Count+" part(s)");
        Put(detail,Scene(p,206)).Margin=new Thickness(0,0,0,18);
        if(!p.lighting) {
            Put(detail,Label("Lighting unavailable",18,"Ink",true));
            var hint=Put(detail,Label(p.type=="fan" && p.model.Contains("Silent Wings 4")?
                "Silent Wings 4 fans have no LEDs. Fan speed controls are planned for a later release.":
                "This component has no simulated lighting. Choose Edit to enable a preview.",14,"Muted"));
            hint.TextWrapping=TextWrapping.Wrap; return;
        }
        Lighting(p);
    }
    void Lighting(Part p) {
        var bar=Put(detail,new DockPanel());
        var target=glow;
        var identify=Put(bar,Btn("Preview pulse",delegate{Pulse(target);},true),Dock.Right);
        identify.ToolTip="Pulse blue twice in the preview for three seconds";
        Put(bar,Label("Lighting preview",18,"Ink",true));
        var line=Put(detail,new DockPanel{Margin=new Thickness(0,14,0,6)});
        var hex=Put(line,new TextBox{Text=p.hex,Width=102,MaxLength=7,VerticalAlignment=VerticalAlignment.Center},Dock.Right);
        NameControl(hex,"Hex colour");
        var swatches=Put(line,new WrapPanel());
        foreach(var colour in new[]{"#FF5175","#FF913D","#FFCF44","#43DA91","#23CFEC","#4380FF","#9866FF","#EE61DB","#FFFFFF"}) {
            var sw=Put(swatches,Btn("",delegate{hex.Text=colour;}));
            sw.Width=sw.Height=32; sw.Margin=new Thickness(0,3,6,3); sw.Background=Paint(colour);
            sw.ToolTip=colour; NameControl(sw,colour);
            sw.Content=new Border{Width=25,Height=25,CornerRadius=new CornerRadius(6),BorderThickness=new Thickness(1),BorderBrush=Paint("#36909090")};
            sw.Padding=new Thickness(0);
        }
        var warning=Put(detail,Label("",12,"Muted"));
        hex.TextChanged+=delegate{
            string value=hex.Text.Trim().TrimStart('#');
            if(!System.Text.RegularExpressions.Regex.IsMatch(value,"^[0-9A-Fa-f]{6}$")) {
                warning.Text="Enter six hex digits, for example #9866FF."; return;
            }
            warning.Text=""; p.hex="#"+value.ToUpperInvariant(); target.Color=Paint(p.hex).Color;
            var row=(DockPanel)((ListBoxItem)list.SelectedItem).Content;
            ((TextBlock)row.Children[0]).Foreground=Paint(p.hex);
            SaveSoon();
        };
        hex.LostFocus+=delegate{hex.Text=p.hex;};
        var level=Put(detail,new DockPanel());
        var valueLabel=Put(level,Label(p.brightness+"%",14,"Ink",true),Dock.Right);
        Put(level,Label("Brightness",14,"Ink",true));
        var slider=Put(detail,new Slider{Maximum=100,Value=p.brightness,IsSnapToTickEnabled=true,Margin=new Thickness(0,10,0,0)});
        NameControl(slider,"Brightness");
        slider.ValueChanged+=delegate{
            p.brightness=(int)slider.Value; target.Opacity=p.brightness/100.0;
            valueLabel.Text=p.brightness+"%"; SaveSoon();
        };
    }

    void Edit(Part p) {
        var dlg=new Window{Owner=this,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Title=p==null?"Add component":"Edit component",Width=435,SizeToContent=SizeToContent.Height,
            ResizeMode=ResizeMode.NoResize,Background=B("Panel"),Resources=Resources,FontSize=14};
        dlg.Content=Editor(p,dlg,delegate{dlg.DialogResult=true;});
        if(dlg.ShowDialog()==true) {SaveSoon(); RenderPage();}
    }
    StackPanel Editor(Part p,Window dlg,Action accept) {
        var body=new StackPanel{Margin=new Thickness(24)};
        Put(body,Label("Component type",14,"Ink",true));
        var type=Put(body,new ComboBox{ItemsSource=kinds.Select(Kind).ToList(),SelectedIndex=p==null?0:Array.IndexOf(kinds,p.type),
            Padding=new Thickness(8),Margin=new Thickness(0,6,0,16),Foreground=Brushes.Black});
        NameControl(type,"Component type");
        Put(body,Label("Name or model",14,"Ink",true));
        var name=Put(body,new TextBox{Text=p==null?"":p.model,MaxLength=100,Margin=new Thickness(0,6,0,15)});
        NameControl(name,"Name or model");
        var rgb=Put(body,new CheckBox {Content="Simulate RGB lighting",IsChecked=p==null || p.lighting,Foreground=B("Ink")});
        var actions=Put(body,new DockPanel{Margin=new Thickness(0,24,0,0)});
        var ok=Put(actions,Btn(p==null?"Add":"Save",delegate{
            var kind=kinds[type.SelectedIndex]; string model=name.Text.Trim();
            if(p==null) current=pc.Add(kind,model,rgb.IsChecked==true);
            else {p.type=kind;p.model=model;p.lighting=rgb.IsChecked==true;}
            accept();
        },true),Dock.Right);
        ok.IsDefault=true;
        Action check=delegate{ok.IsEnabled=type.SelectedIndex>=0 && !String.IsNullOrWhiteSpace(name.Text);};
        name.TextChanged+=delegate{check();}; type.SelectionChanged+=delegate{check();}; check();
        var cancel=Put(actions,Btn("Cancel",delegate{dlg.Close();}),Dock.Right);
        cancel.IsCancel=true; cancel.Margin=new Thickness(0,0,8,0);
        if(p!=null) Put(actions,Btn("Remove",delegate{
            if(MessageBox.Show(dlg,"Remove "+p.model+" from this setup?","Remove component",MessageBoxButton.YesNo)==MessageBoxResult.Yes) {
                pc.parts.Remove(p); current=null;
                foreach(var key in pc.outputs.Keys.ToArray()) {
                    pc.outputs[key].parts.Remove(p.id);
                    if(pc.outputs[key].parts.Count==0)pc.outputs.Remove(key);
                }
                dlg.DialogResult=true;
            }
        }),Dock.Left).HorizontalAlignment=HorizontalAlignment.Left;
        if(dlg!=null) dlg.Loaded+=delegate{name.Focus();name.SelectAll();};
        return body;
    }
}
