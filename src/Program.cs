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
                    using(var sdk=new OpenRgb()) File.WriteAllLines(Path.Combine(folder,"outputs.log"),sdk.List().Select(x=>x.ToString()));
                    return 0;
                } catch(Exception ex) {File.WriteAllText(Path.Combine(folder,"outputs.log"),ex.ToString());return 1;}
            }
            var app=new Application();
            if(phase!=null) {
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
            if(list.Items.Count!=0) throw new Exception("Empty laptop");
            Start(Inventory.Reference());
            if(list.Items.Count!=15 || pc.parts.Count(x=>x.type=="fan")!=4 ||
               pc.parts.Count(x=>x.type=="monitor")!=2 || pc.parts.Any(x=>x.type=="fan" && x.lighting))
                throw new Exception("Fixture mismatch");
            Snapshot(Path.Combine(folder,"desktop"));
            for(int i=0;i<15;i++) list.SelectedIndex=i;
            TestEdit(pc.parts[0],"cpu","Renamed CPU");
            TestEdit(null,"mouse","Test mouse");
            pc.outputs["test"]=new Mapping{name="Shared",parts=pc.parts.Take(2).Select(p=>p.id).ToList()};
            var hex=detail.Children.OfType<DockPanel>().SelectMany(d=>d.Children.OfType<TextBox>()).Single();
            hex.Text="invalid";
            if(current.hex=="invalid") throw new Exception("Invalid hex accepted");
            hex.Text="#FF5175";
            detail.Children.OfType<Slider>().Single().Value=41;
            Pulse(glow);
            SaveSoon(); if(!Flush()) throw new Exception("Save failed");
        } else {
            if(pc.parts.Count!=16 || pc.parts[0].model!="Renamed CPU" || pc.parts.Last().model!="Test mouse" ||
                pc.parts.Last().hex!="#FF5175" || pc.parts.Last().brightness!=41 ||
                pc.outputs["test"].parts.Count!=2 || pc.outputs["test"].name!="Shared" ||
                pc.theme!="Dark") throw new Exception("Restart failed");
            theme="Light";RenderPage();Snapshot(Path.Combine(folder,"light"));
        }
    }
}
