using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Collections.Generic;

partial class Studio {
    Frame pendingFrame,undo,blackout;
    string pendingHex;
    int pendingLevel;
    bool sending;
    string lastEdit="";
    DateTime lastTime;
    TextBlock feedback;
    Button undoButton,blackButton;
    StackPanel controls;
    List<Output> Selection() {return Ready().Where(z=>selectedKeys.Contains(z.Key)).ToList();}

    void EditorPage() {
        var side=new DockPanel();
        var card=Put(host,Card(side,16),Dock.Left);card.Width=234;card.Margin=new Thickness(0,0,16,0);
        Put(side,Label("Choose lights",18,"Ink",true));
        Note(side,"Select one or more. Changes apply immediately.");
        Put(side,Btn("Identify lights",delegate{Go("Identify");}),Dock.Bottom);
        var options=new StackPanel();
        Put(side,new ScrollViewer{Content=options,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        selectedKeys.IntersectWith(Ready().Select(x=>x.Key));
        foreach(var group in outputs.GroupBy(z=>z.Controller).OrderByDescending(g=>g.Any(z=>z.Ready))) {
            var head=Put(options,Label(group.Key,13,"Muted",true));
            head.Margin=new Thickness(0,8,0,10);head.TextWrapping=TextWrapping.Wrap;
            foreach(var zone in group.OrderByDescending(z=>selectedKeys.Contains(z.Key)).ThenByDescending(z=>z.Ready)) {
                bool enabled=Ready().Contains(zone);
                var box=Put(options,new CheckBox{IsEnabled=enabled,IsChecked=enabled && selectedKeys.Contains(zone.Key),
                    Content=Alias(zone),Foreground=B("Ink"),Margin=new Thickness(0,4,0,2),ToolTip=zone.ToString()});
                string reason=zone.Colours.Length==0?"No LEDs configured":zone.Mode!="Direct"?zone.Mode+" · requires Direct":
                    !enabled?"Unknown or duplicate output":zone.Colours.Length+" LED"+(zone.Colours.Length==1?"":"s");
                Put(options,Label(reason,12,"Muted")).Margin=new Thickness(18,0,0,8);
                box.Click+=delegate {
                    if(box.IsChecked==true)selectedKeys.Add(zone.Key);else selectedKeys.Remove(zone.Key);
                    BuildControls();
                };
            }
        }
        var right=new DockPanel();
        Put(host,Card(right,18));
        var top=Put(right,new DockPanel());
        blackButton=Put(top,Btn(blackout==null?"Blackout all":"Restore all",delegate{
            Queue(blackout??Frame.Solid(Ready(),0),blackout==null?"blackout":"restore");
        }),Dock.Right);
        blackButton.ToolTip="All available Direct outputs, including unchecked zones";
        blackButton.IsEnabled=Ready().Any() || blackout!=null;
        undoButton=Put(top,Btn("Undo",delegate{Queue(undo,"undo");}),Dock.Right);
        undoButton.IsEnabled=undo!=null && blackout==null;undoButton.Margin=new Thickness(0,0,6,0);
        Put(top,Label("Colour",18,"Ink",true));
        feedback=Note(right,blackout!=null?"Blackout active. Restore before editing.":"Edits apply immediately to checked outputs.");
        controls=new StackPanel();
        Put(right,new ScrollViewer{Content=controls,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        BuildControls();
    }

    ComboBox ledChoice;
    void BuildControls(int led=-1) {
        ledChoice=null;
        controls.Children.Clear();var zones=Selection();
        if(blackout!=null){Note(controls,"Restore all returns every affected LED to its pre-blackout colour.");return;}
        if(zones.Count==0) {
            Note(controls,Ready().Any()?"Select a lighting output on the left. Selecting alone never changes a light.":
                "No writable zones. Start the OpenRGB SDK server on port 6742. Configure Direct mode and verified LED counts in OpenRGB, then refresh.");
            return;
        }
        var first=zones[0];
        if(zones.Count==1 && first.Colours.Length>1) {
            var choose=Put(controls,new DockPanel{Margin=new Thickness(0,0,0,10)});
            Put(choose,Label("Edit",13,"Ink",true),Dock.Left).Width=60;
            ledChoice=Put(choose,new ComboBox{Foreground=Brushes.Black,Padding=new Thickness(6),
                ItemsSource=new[]{"All "+first.Colours.Length+" LEDs"}.Concat(Enumerable.Range(1,first.Colours.Length).Select(i=>"LED "+i)).ToArray(),
                SelectedIndex=led+1});
            NameControl(ledChoice,"LED selection");
            ledChoice.SelectionChanged+=delegate(object sender,SelectionChangedEventArgs e){
                if(sender==ledChoice && ledChoice.SelectedIndex>=0 && !sending)BuildControls(ledChoice.SelectedIndex-1);
            };
        }
        string initial=Frame.Hex(first.Colours[Math.Max(led,0)]);
        string remembered;
        int level=100,savedLevel;
        if(pc.baseColours.TryGetValue(first.Key,out remembered) && pc.levels.TryGetValue(first.Key,out savedLevel)
            && savedLevel>=0 && savedLevel<=100 && System.Text.RegularExpressions.Regex.IsMatch(remembered??"","^#[0-9A-F]{6}$")
            && zones.All(z=>z.Colours.All(v=>v==Frame.Colour(remembered,savedLevel)))) {
            initial=remembered;level=savedLevel;
        }
        var swatch=Put(controls,new Border{Height=68,Background=Paint(initial),CornerRadius=new CornerRadius(10)});
        var caption=Put(controls,Label(String.Join("  +  ",zones.Select(Alias)),14,"Ink",true));
        caption.Margin=new Thickness(0,6,0,6);caption.ToolTip=caption.Text;
        if(led<0 && zones.SelectMany(z=>z.Colours).Distinct().Count()>1)Note(controls,"Mixed colours. Editing sets all selected LEDs to the chosen colour.");
        var row=Put(controls,new DockPanel{Margin=new Thickness(0,6,0,8)});
        var input=Put(row,new TextBox{Text=initial,MaxLength=7,Width=98},Dock.Left);
        NameControl(input,"HEX colour");
        var favourite=Put(row,Btn("☆",delegate{}),Dock.Right);
        favourite.ToolTip="Add or remove favourite";NameControl(favourite,"Toggle favourite");
        var colours=Put(row,new WrapPanel{Margin=new Thickness(8,0,6,0)});
        var saved=Put(controls,new WrapPanel());
        var sliders=new Slider[7];var values=new TextBlock[7];
        string[] names={"Red","Green","Blue","Hue","Saturation","Value","Brightness"};
        int[] limits={255,255,255,359,100,100,100};
        var advanced=Put(controls,Btn("Show RGB and HSV sliders",delegate{}));
        advanced.Margin=new Thickness(0,6,0,4);
        advanced.HorizontalAlignment=HorizontalAlignment.Left;
        advanced.Padding=new Thickness(9,6,9,6);
        bool expanded=false;
        advanced.Click+=delegate{
            expanded=!expanded;
            advanced.Content=expanded?"Hide RGB and HSV sliders":"Show RGB and HSV sliders";
            for(int j=0;j<6;j++)((DockPanel)sliders[j].Parent).Visibility=expanded?Visibility.Visible:Visibility.Collapsed;
        };
        for(int i=0;i<7;i++){
            var line=Put(controls,new DockPanel{Margin=new Thickness(0,i==3||i==6?10:4,0,4)});
            if(i<6)line.Visibility=Visibility.Collapsed;
            Put(line,Label(names[i],13,"Ink",true),Dock.Left).Width=87;
            values[i]=Put(line,Label("",13,"Muted"),Dock.Right);values[i].Width=45;values[i].TextAlignment=TextAlignment.Right;
            sliders[i]=Put(line,new Slider{Maximum=limits[i],IsSnapToTickEnabled=true,TickFrequency=1});
            NameControl(sliders[i],names[i]);
        }
        bool updating=false;
        string hex=initial;sliders[6].Value=level;
        Action<string,bool,bool> sync=(s,hsv,live)=>{
            if(updating)return;updating=true;
            hex=s;input.Text=s;input.BorderBrush=B("Muted");
            var c=Paint(s).Color;
            sliders[0].Value=c.R;sliders[1].Value=c.G;sliders[2].Value=c.B;
            if(!hsv) {
                double max=Math.Max(c.R,Math.Max(c.G,c.B)),min=Math.Min(c.R,Math.Min(c.G,c.B)),d=max-min;
                double hue=d==0?0:max==c.R?(c.G-c.B)/d:max==c.G?2+(c.B-c.R)/d:4+(c.R-c.G)/d;
                sliders[3].Value=Math.Round((hue*60+360)%360)%360;
                sliders[4].Value=max==0?0:Math.Round(d*100/max);
                sliders[5].Value=Math.Round(max*100/255);
            }
            for(int i=0;i<7;i++)values[i].Text=sliders[i].Value.ToString("0")+(i==3?"°":i>3?"%":"");
            favourite.Content=pc.favourites.Contains(hex)?"★":"☆";
            uint actual=Frame.Colour(hex,(int)sliders[6].Value);
            swatch.Background=Paint(Frame.Hex(actual));swatch.ToolTip=Frame.Hex(actual);
            updating=false;
            if(live) {
                pendingHex=hex;pendingLevel=(int)sliders[6].Value;
                Queue(Frame.Solid(zones,actual),"colour",led);
            }
        };
        Action<Panel,string> chip=(panel,colour)=>{
            var b=Put(panel,Btn("",delegate{sync(colour,false,true);}));
            b.Background=Paint(colour);b.ToolTip=colour;b.Width=b.Height=28;b.Padding=new Thickness(0);
            b.Margin=new Thickness(2,4,2,4);NameControl(b,colour);
            b.Content=new Border{Width=23,Height=23,BorderThickness=new Thickness(1),BorderBrush=Paint("#44909090"),CornerRadius=new CornerRadius(6)};
        };
        foreach(var colour in new[]{"#FF4164","#FF903D","#FFE566","#42E598","#22CFFF","#416AFF","#8B5CF6","#FF65CB","#FFFFFF","#000000"})chip(colours,colour);
        Action stars=delegate{saved.Children.Clear();foreach(var colour in pc.favourites)chip(saved,colour);};
        stars();
        favourite.Click+=delegate{
            if(!pc.favourites.Remove(hex))pc.favourites.Add(hex);
            favourite.Content=pc.favourites.Contains(hex)?"★":"☆";stars();SaveSoon();
        };
        input.TextChanged+=delegate{
            if(updating)return;
            string v=input.Text.TrimStart('#');
            if(System.Text.RegularExpressions.Regex.IsMatch(v,"^[a-fA-F0-9]{6}$"))sync("#"+v.ToUpperInvariant(),false,true);
            else input.BorderBrush=Brushes.OrangeRed;
        };
        input.LostFocus+=delegate{if(input.Text!=hex)sync(hex,false,false);};
        foreach(var slider in sliders)slider.ValueChanged+=delegate(object sender,RoutedPropertyChangedEventArgs<double> e){
            if(updating)return;
            int i=Array.IndexOf(sliders,(Slider)sender);
            string s=i<3?String.Format("#{0:X2}{1:X2}{2:X2}",(int)sliders[0].Value,(int)sliders[1].Value,(int)sliders[2].Value):
                i<6?Hsv(sliders[3].Value,sliders[4].Value/100,sliders[5].Value/100):hex;
            sync(s,i>=3,true);
        };
        sync(initial,false,false);
    }
    static string Hsv(double h,double s,double v) {
        Func<double,int> channel=n=>{
            double k=(n+h/60)%6;
            return (int)Math.Round(255*v*(1-s*Math.Max(0,Math.Min(1,Math.Min(k,4-k)))));
        };
        return String.Format("#{0:X2}{1:X2}{2:X2}",channel(5),channel(3),channel(1));
    }

    async void Queue(Frame next,string operation,int led=-1) {
        if(next==null || next.Count==0 || (sending && operation!="colour"))return;
        pendingFrame=next;
        if(ledChoice!=null)ledChoice.IsEnabled=false;
        if(sending)return;
        sending=true;LockNav(true);blackButton.IsEnabled=undoButton.IsEnabled=false;
        var side=((Border)host.Children[0]);side.IsEnabled=false;
        if(operation!="colour")controls.IsEnabled=false;
        feedback.Text="Applying…";
        bool redraw=operation!="colour";
        try {
            while(pendingFrame!=null) {
                if(operation=="colour")await Task.Delay(55);
                var frame=pendingFrame;pendingFrame=null;
                var baseHex=pendingHex;int baseLevel=pendingLevel;
                List<Output> result=null;
                var previous=await Task.Run(()=>{using(var sdk=connect())return frame.Apply(sdk,out result,led);});
                outputs=result;
                if(operation=="colour" && led<0) {
                    foreach(string key in frame.Keys) {
                        pc.baseColours[key]=baseHex;pc.levels[key]=baseLevel;
                    }
                    SaveSoon();
                }
                if(operation=="blackout")blackout=previous;
                else if(operation=="restore")blackout=null;
                else if(operation=="undo")undo=null;
                else if(lastEdit!="colour" || undo==null || !undo.Keys.SequenceEqual(frame.Keys) ||
                    (DateTime.UtcNow-lastTime).TotalMilliseconds>500)undo=previous;
                lastTime=DateTime.UtcNow;lastEdit=operation;
                feedback.Text="OpenRGB confirmed  ·  "+frame.Count+" output"+(frame.Count==1?"":"s");
            }
        } catch(Exception ex) {
            pendingFrame=null;feedback.Text=ex.Message;
            controls.IsEnabled=false;connection="Write failed. Refresh before retrying.";redraw=false;
        } finally {
            if(ledChoice!=null)ledChoice.IsEnabled=true;
            sending=false;LockNav(false);side.IsEnabled=true;
            blackButton.IsEnabled=true;undoButton.IsEnabled=undo!=null && blackout==null;
            if(redraw)RenderPage();
        }
    }
}
