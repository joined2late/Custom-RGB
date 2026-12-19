using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Studio {
    [STAThread]
    static int Main(string[] args) {
        var folder=AppDomain.CurrentDomain.BaseDirectory;
        string phase=args.Length==1 && args[0]=="--test-create"?"create":
            args.Length==1 && args[0]=="--test-restart"?"restart":null;
        try {
            if(args.Length==1 && args[0]=="--outputs") {
                try {
                    using(var sdk=new OpenRgb()) {
                        var all=sdk.List();
                        File.WriteAllLines(Path.Combine(folder,"outputs.log"),all.Select(x=>x.ToString()));
                        var previewApp=new Application();
                        var preview=new Studio(null){pc=Inventory.Reference(),theme="Dark",outputs=all};
                        preview.connection="OpenRGB connected   ·   "+preview.Ready().Count()+" of "+all.Count+" outputs available";
                        preview.RenderPage();preview.Snapshot(Path.Combine(folder,"home-live"));
                        var first=preview.Ready().OrderByDescending(x=>x.Colours.Length).FirstOrDefault();
                        if(first!=null)preview.selectedKeys.Add(first.Key);
                        preview.Go("Lighting");preview.Snapshot(Path.Combine(folder,"lighting-live"));
                        preview.Go("Effects");preview.Snapshot(Path.Combine(folder,"effects-live"));
                    }
                    return 0;
                } catch(Exception ex) {File.WriteAllText(Path.Combine(folder,"outputs.log"),ex.ToString());return 1;}
            }
            var app=new Application();
            if(phase!=null) {
                System.Threading.SynchronizationContext.SetSynchronizationContext(
                    new System.Windows.Threading.DispatcherSynchronizationContext(app.Dispatcher));
                string path=Path.Combine(folder,"test-profile.json");
                var w=new Studio(phase=="create"?null:path);
                w.file=path;
                w.Test(phase,folder);
                File.WriteAllText(Path.Combine(folder,phase+".log"),"PASS "+phase);
                return 0;
            }
            bool created;
            using(var guard=new System.Threading.Mutex(true,@"Local\CustomRGBPreview01",out created)) {
                if(!created){MessageBox.Show("Custom-RGB is already running."); return 0;}
                return app.Run(new Studio(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Custom-RGB","preview.json")));
            }
        } catch(Exception e) {
            if(phase!=null) File.WriteAllText(Path.Combine(folder,phase+".log"),e.ToString());
            else MessageBox.Show("Could not open Custom-RGB. Your saved setup has been left in place.\n"+e.Message);
            return 1;
        }
    }
    void TestEdit(Part p,string kind,string model) {
        bool accepted=false;
        var form=Editor(p,null,delegate{accepted=true;});
        form.Children.OfType<ComboBox>().Single().SelectedIndex=Array.IndexOf(kinds,kind);
        form.Children.OfType<TextBox>().Single().Text=model;
        var submit=form.Children.OfType<DockPanel>().Single().Children.OfType<Button>().Single(b=>b.IsDefault);
        if(!submit.IsEnabled) throw new Exception("Editor failed validation");
        submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if(!accepted) throw new Exception("Editor failed to submit");
        SaveSoon();RenderPage();
    }
    void Snapshot(string name) {
        page.Measure(new Size(1080,720));page.Arrange(new Rect(0,0,1080,720));page.UpdateLayout();
        var image=new RenderTargetBitmap(1080,720,96,96,PixelFormats.Pbgra32);
        var fill=new DrawingVisual();
        using(var context=fill.RenderOpen()) context.DrawRectangle(Background,null,new Rect(0,0,1080,720));
        image.Render(fill);
        image.Render(page);
        var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
        using(var fileOut=File.Create(name+".png")) encoder.Save(fileOut);
    }
    void Test(string phase,string folder) {
        if(phase=="create") {
            new ZoneTests().Run();
            var parsed=Discovery.Parse(String.Join("\n",Enumerable.Repeat("**Case Fan** | [be quiet! Silent Wings 4](https://example.org) | $33",4)
                .Concat(Enumerable.Repeat("Monitor: Dell 180 Hz ($200 @ Shop)",2)))) ;
            if(parsed.Count!=6 || parsed.Count(x=>x.type=="fan")!=4 || parsed.Count(x=>x.model=="Dell 180 Hz")!=2 ||
                Discovery.Defaults(parsed.Take(1).ToList(),parsed).Count(x=>x)!=5 ||
                Discovery.Parse("Memory: G.Skill 64 GB (2 x 32 GB) RGB\nMystery part").Count!=3)
                throw new Exception("Import failed");
            var missing=new System.Collections.Generic.List<string>();
            var detected=Discovery.Scan(missing);
            File.WriteAllText(Path.Combine(folder,"scan.log"),String.Join(", ",detected.GroupBy(x=>x.type).Select(g=>g.Key+" "+g.Count()))+"; unavailable: "+String.Join(",",missing));
            theme="Dark"; RenderPage();Snapshot(Path.Combine(folder,"setup"));
            Start(new Inventory{type="laptop"});
            Go("Devices");
            if(list.Items.Count!=0) throw new Exception("Empty laptop");
            Start(Inventory.Reference());
            var fake=new ZoneTests();
            connect=()=>fake;
            outputs=fake.Example();
            connection="Simulated controller";
            RenderPage();
            Snapshot(Path.Combine(folder,"home"));
            Go("Import");Snapshot(Path.Combine(folder,"import"));
            Go("Devices");
            if(list.Items.Count!=15 || pc.parts.Count(x=>x.type=="fan")!=4 ||
               pc.parts.Count(x=>x.type=="monitor")!=2 || pc.parts.Any(x=>x.type=="fan" && x.lighting))
                throw new Exception("Fixture mismatch");
            Snapshot(Path.Combine(folder,"desktop"));
            for(int i=0;i<15;i++) list.SelectedIndex=i;
            TestEdit(pc.parts[0],"cpu","Renamed CPU");
            TestEdit(null,"mouse","Test mouse");
            pc.outputs["test"]=new Mapping{name="Shared",parts=pc.parts.Take(2).Select(p=>p.id).ToList()};
            selectedKeys.Add("test");Go("Lighting");
            Snapshot(Path.Combine(folder,"lighting"));
            if(controls.Children.OfType<DockPanel>().SelectMany(d=>d.Children.OfType<Slider>()).Count()!=7)
                throw new Exception("Missing lighting controls");
            var input=controls.Children.OfType<DockPanel>().SelectMany(d=>d.Children.OfType<TextBox>()).Single();
            input.Text="#FF5175";WaitForWrites();
            if(Frame.Hex(fake.List()[0].Colours[0])!="#FF5175")throw new Exception("Editor write failed");
            undoButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));WaitForWrites();
            if(fake.List()[0].Colours[0]!=0x010203)throw new Exception("UI undo failed: "+feedback.Text);
            blackButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));WaitForWrites();
            if(fake.List().Take(2).Any(o=>o.Colours.Any(c=>c!=0)))throw new Exception("Blackout failed");
            blackButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));WaitForWrites();
            if(fake.List()[1].Colours[0]!=42 || fake.List()[0].Colours[1]!=0x040506)throw new Exception("Group restore failed");
            selectedKeys.Add("other");BuildControls();
            var sliders=controls.Children.OfType<DockPanel>().SelectMany(d=>d.Children.OfType<Slider>()).ToArray();
            sliders[0].Value=200;sliders[6].Value=50;WaitForWrites();
            if(fake.List().Take(2).Any(z=>z.Colours.Any(v=>(v&255)!=100)))throw new Exception("Linked brightness");
            var snapshot=new Frame(fake.List().Take(2));
            Go("Effects");
            play.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            System.Threading.Thread.Sleep(250);
            if(fake.List()[0].Colours.SequenceEqual(snapshot["test"]))throw new Exception("Playback did not start");
            Go("Home");
            WaitForWrites();
            if(tab!="Home")throw new Exception("Navigation did not complete");
            snapshot.Verify(fake.List());
            foreach(int index in Enumerable.Range(0,Animation.Names.Length)) {
                var fx=new Animation{Kind=index};
                if(fx.Strip(13,0).SequenceEqual(fx.Strip(13,.21)))throw new Exception("Effect did not move");
                var test=new Playback(()=>fake);
                using(var token=new System.Threading.CancellationTokenSource(150))
                    test.Run(fake.List().Take(2).ToList(),()=>fx,token.Token);
                snapshot.Verify(fake.List());
            }
            selectedKeys.Remove("other");Go("Lighting");
            ledChoice.SelectedIndex=2;
            var individual=controls.Children.OfType<DockPanel>().SelectMany(d=>d.Children.OfType<TextBox>()).Single();
            individual.Text="#00FF00";WaitForWrites();
            if(fake.List()[0].Colours[1]!=Frame.Colour("#00FF00",50) || fake.List()[0].Colours[0]!=snapshot["test"][0])
                throw new Exception("Individual LED edit failed");
            pc.favourites.Add("#FF5175");
            SaveSoon(); if(!Flush()) throw new Exception("Save failed");
        } else {
            if(pc.parts.Count!=16 || pc.parts[0].model!="Renamed CPU" || pc.parts.Last().model!="Test mouse" ||
                pc.favourites.Single()!="#FF5175" || pc.levels["test"]!=50 || pc.levels["other"]!=50 ||
                pc.outputs["test"].parts.Count!=2 || pc.outputs["test"].name!="Shared" ||
                pc.theme!="Dark") throw new Exception("Restart failed");
            theme="Light";RenderPage();Snapshot(Path.Combine(folder,"light"));
        }
    }
    void WaitForWrites() {
        var deadline=DateTime.UtcNow.AddSeconds(4);
        while((sending || playing!=null) && DateTime.UtcNow<deadline) {
            Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background,new Action(delegate{}));
            System.Threading.Thread.Sleep(5);
        }
        if(sending || playing!=null)throw new Exception("Write timeout");
    }
}
