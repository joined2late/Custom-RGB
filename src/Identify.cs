using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

interface ZoneLink : IDisposable {
    List<Output> List();
    void Set(Output zone,uint[] values);
}

class Identification {
    public Output Pending;
    public bool Busy;
    readonly Func<ZoneLink> connect;
    public Identification(Func<ZoneLink> open) {connect=open;}

    static Output Find(List<Output> all,Output expected) {
        var matches=all.Where(o=>o.Key==expected.Key).ToArray();
        if(matches.Length!=1 || !matches[0].Ready || matches[0].Colours.Length!=expected.Colours.Length)
            throw new IOException("Output missing, ambiguous or no longer in Direct mode. Reconnect and refresh.");
        return matches[0];
    }
    static void Check(List<Output> all,Output target,uint[] expected) {
        if(!Find(all,target).Colours.SequenceEqual(expected))
            throw new IOException("OpenRGB colour readback differed. Check for another lighting app.");
    }
    public void Restore() {
        if(Pending==null) return;
        using(var sdk=connect()) Restore(sdk);
    }
    void Restore(ZoneLink sdk) {
        Output target=Find(sdk.List(),Pending);
        sdk.Set(target,Pending.Colours);
        Check(sdk.List(),target,Pending.Colours);
        Pending=null;
    }
    public void Run(Output selected,bool steady,CancellationToken stop,int interval=750) {
        if(Pending!=null || Busy) throw new InvalidOperationException("Finish restoration first.");
        Busy=true;
        try {
            using(var sdk=connect()) {
                var before=sdk.List();
                var original=Find(before,selected);
                var blue=Enumerable.Repeat(0x00FF4000u,original.Colours.Length).ToArray();
                var dim=Enumerable.Repeat(0x00180800u,original.Colours.Length).ToArray();
                try {
                    for(int i=0;i<(steady?1:4);i++) {
                        if(stop.IsCancellationRequested) break;
                        var now=sdk.List();
                        var target=Find(now,original);
                        Check(now,original,i==0?original.Colours:i%2==1?blue:dim);
                        Pending=original;
                        var frame=i%2==0?blue:dim;
                        sdk.Set(target,frame);
                        Check(sdk.List(),target,frame);
                        if(stop.WaitHandle.WaitOne(steady?4*interval:interval)) break;
                    }
                } finally {
                    if(Pending!=null) {
                        try {Restore(sdk);} catch(IOException) {Restore();}
                    }
                }
                var after=sdk.List();
                foreach(var other in before.Where(o=>o.Ready && o.Device==original.Device))
                    Check(after,other,other.Colours);
            }
        } finally {Busy=false;}
    }
}

partial class Studio {
    void Outputs() {
        var body=new StackPanel{Margin=new Thickness(24)};
        var dlg=Dialog("Identify physical lighting",body);
        Put(body,Label("Lighting outputs",24,"Ink",true));
        Note(body,"OpenRGB SDK  ·  localhost:6742. Use Direct mode with a configured LED count. Pause competing effects. Only the selected zone will be tested.");
        var picker=Put(body,new ComboBox{Padding=new Thickness(6),Foreground=System.Windows.Media.Brushes.Black});
        NameControl(picker,"Controller and output");
        var info=Note(body,"");
        var steady=Put(body,new CheckBox{Content="Use steady blue instead of two pulses",Foreground=B("Ink")});
        var toolbar=Put(body,Row());toolbar.Margin=new Thickness(0,14,0,0);
        var identify=Put(toolbar,Btn("Test physical LEDs",delegate{},true));
        var stop=Put(toolbar,Btn("Stop",delegate{}));stop.Margin=new Thickness(8,0,8,0);
        var refresh=Put(toolbar,Btn("Refresh",delegate{}));
        var message=Note(body,"");
        Put(body,Label("What lit up?",18,"Ink",true));
        Note(body,"Choose all parts that responded together. If nothing lit up, clear the mapping or retry.");
        var alias=Put(body,new TextBox{MaxLength=80});
        alias.ToolTip="Optional name for this output or shared group";
        NameControl(alias,"Output or group name");
        var boxes=Put(body,new StackPanel{Margin=new Thickness(0,10,0,10)});
        var actions=Put(body,Row());
        var save=Put(actions,Btn("Save mapping",delegate{},true));
        var clear=Put(actions,Btn("Nothing lit up",delegate{}));clear.Margin=new Thickness(8,0,0,0);
        var test=new Identification(()=>new OpenRgb());
        CancellationTokenSource cancel=null;
        bool working=false;
        Output selected=null;
        Action update=delegate {
            bool ready=!working && test.Pending==null;
            picker.IsEnabled=steady.IsEnabled=ready;
            stop.IsEnabled=working && cancel!=null;
            refresh.IsEnabled=!working;
            refresh.Content=test.Pending==null?"Refresh":"Retry restoration";
            identify.IsEnabled=ready && selected!=null && selected.Ready;
            alias.IsEnabled=actions.IsEnabled=boxes.IsEnabled=ready && selected!=null;
        };
        picker.SelectionChanged+=delegate {
            selected=picker.SelectedItem as Output;
            boxes.Children.Clear();alias.Text="";message.Text="";info.Text="";
            update(); if(selected==null)return;
            info.Text=selected.Colours.Length==0?"No LEDs configured. Verify the header wiring and count in OpenRGB.":
                !selected.Ready?"Requires Direct mode with 1–4096 LEDs. Settings stay unchanged.":"Ready for a three-second test. Stop restores the original colours.";
            Mapping map;
            if(!pc.outputs.TryGetValue(selected.Key,out map)) map=new Mapping();
            alias.Text=map.name;
            if(!String.IsNullOrWhiteSpace(map.name))message.Text="Mapped to "+map.name;
            foreach(var part in pc.parts) {
                var similar=pc.parts.Where(p=>p.type==part.type).ToList();
                string label=Kind(part.type)+(similar.Count>1?" "+(similar.IndexOf(part)+1):"")+"  ·  "+part.model;
                Put(boxes,new CheckBox{Content=label,Tag=part.id,Foreground=B("Ink"),IsChecked=map.parts.Contains(part.id),Margin=new Thickness(0,4,0,4)});
            }
        };
        save.Click+=delegate {
            var ids=boxes.Children.OfType<CheckBox>().Where(b=>b.IsChecked==true).Select(b=>(string)b.Tag).ToList();
            if(ids.Count==0){message.Text="Choose a component first.";return;}
            pc.outputs[selected.Key]=new Mapping{name=alias.Text.Trim(),parts=ids};
            SaveSoon(); if(Flush()) message.Text="Saved "+ids.Count+" linked component(s).";
        };
        clear.Click+=delegate {
            pc.outputs.Remove(selected.Key);alias.Text="";
            foreach(CheckBox b in boxes.Children)b.IsChecked=false;
            SaveSoon();if(Flush())message.Text="Unmapped. Check the connection or try another output.";
        };
        refresh.Click+=async delegate {
            working=true;update();message.Text="Connecting…";
            try {
                if(test.Pending!=null) {
                    await Task.Run(()=>test.Restore());message.Text="Original colours restored.";return;
                }
                picker.ItemsSource=null;
                var all=await Task.Run(()=>{using(var sdk=new OpenRgb())return sdk.List();});
                picker.ItemsSource=all;
                picker.SelectedItem=all.FirstOrDefault(x=>x.Ready)??all.FirstOrDefault();
                if(all.Count==0)message.Text="No outputs detected.";
            } catch(Exception ex){message.Text="Check the OpenRGB SDK server, then retry. "+ex.Message;}
            finally {working=false;update();}
        };
        stop.Click+=delegate{if(cancel!=null)cancel.Cancel();};
        identify.Click+=async delegate {
            if(working || selected==null || !selected.Ready)return;
            working=true;cancel=new CancellationTokenSource();update();
            message.Text="Testing "+selected.Name+"…";
            bool solid=steady.IsChecked==true;
            try {
                await Task.Run(()=>test.Run(selected,solid,cancel.Token));
                message.Text=(cancel.IsCancellationRequested?"Stopped. ":"Finished. ")+"OpenRGB reports the original colours.";
            } catch(Exception ex){
                message.Text=(test.Pending!=null?"State unknown. Reconnect and retry restoration. ":"Test interrupted. ")+ex.Message;
            } finally {cancel.Dispose();cancel=null;working=false;update();}
        };
        dlg.Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e){
            if(working){e.Cancel=true;if(cancel!=null)cancel.Cancel();}
            else if(test.Pending!=null) e.Cancel=MessageBox.Show(dlg,"Restoration is unconfirmed. Close and discard the saved colours?","Unrestored lighting",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes;
        };
        dlg.Loaded+=delegate{refresh.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));};
        dlg.ShowDialog();
    }
}
