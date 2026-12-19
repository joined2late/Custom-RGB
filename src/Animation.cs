using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Diagnostics;
using System.Collections.Generic;

class Animation {
    public static readonly string[] Names={"Rainbow","Breathing","Gradient","Chase","Ripple"};
    public int Kind;
    public double Speed=1;
    public bool Reverse;
    public int Brightness=80;
    public uint A=0xFF568C,B=0xDED622;

    static uint Mix(uint a,uint b,double t,double gain) {
        uint colour=0;
        for(int shift=0;shift<24;shift+=8) {
            double c=(a>>shift&255)*(1-t)+(b>>shift&255)*t;
            colour|=(uint)Math.Round(Math.Min(255,c*gain))<<shift;
        }
        return colour;
    }
    static readonly uint[] wheel={0x4040FF,0x00CEFF,0x50FF30,0xFFEA20,0xFF4030,0xFC20E0,0x4040FF};
    static double Wrap(double x){return x-Math.Floor(x);}
    public uint Pixel(double position,double phase) {
        double t=Wrap(position+(Reverse?phase:-phase));
        double gain=Brightness/100.0;
        switch(Kind) {
            case 0:
                double index=t*6;
                return Mix(wheel[(int)index],wheel[(int)index+1],index%1,gain);
            case 1:return Mix(A,A,0,gain*(.54+.46*Math.Cos(phase*2*Math.PI)));
            case 2:return Mix(A,B,.5-.5*Math.Cos(t*2*Math.PI),gain);
            case 3:return Mix(A,B,t,gain*(.045+.955*Math.Pow(1-t,5)));
            default:
                double wave=Wrap(Math.Abs(position-.5)*2+(Reverse?phase:-phase));
                return Mix(A,B,wave,gain*(.08+.92*Math.Pow(.5+.5*Math.Cos(wave*2*Math.PI),4)));
        }
    }
    public uint[] Strip(int count,double phase) {
        var result=new uint[count];
        for(int i=0;i<count;i++)result[i]=Pixel((double)i/count,phase);
        return result;
    }
}

// One loop owns the connection. It never queues frames behind a slow controller.
class Playback {
    readonly Func<ZoneLink> connect;
    public Frame Original;
    public Playback(Func<ZoneLink> factory){connect=factory;}
    public List<Output> Restore() {
        using(var link=connect()) {
            var all=link.List();
            foreach(var p in Original)Frame.Match(all,p.Key,p.Value.Length);
            foreach(var p in Original)link.Set(Frame.Match(all,p.Key,p.Value.Length),p.Value);
            all=link.List();Original.Verify(all);Original=null;
            return all;
        }
    }
    public List<Output> Run(List<Output> selected,Func<Animation> settings,CancellationToken stop) {
        if(selected.Count==0 || Original!=null)throw new InvalidOperationException("Select an available light.");
        List<Output> restored=null;
        using(var sdk=connect()) {
            var all=sdk.List();
            Original=new Frame(selected.Select(z=>Frame.Match(all,z.Key,z.Colours.Length)));
            try {
                var watch=Stopwatch.StartNew();
                double phase=0,previous=0;
                var last=new Frame();
                while(!stop.IsCancellationRequested) {
                    double now=watch.Elapsed.TotalSeconds;
                    var config=settings();
                    phase+=(now-previous)*config.Speed/4;previous=now;
                    all=sdk.List();
                    foreach(var z in selected) {
                        var live=Frame.Match(all,z.Key,z.Colours.Length);
                        if(last.ContainsKey(z.Key) && !last[z.Key].SequenceEqual(live.Colours))
                            throw new IOException("Another lighting source changed this output. Pause competing effects.");
                        var pixels=config.Strip(live.Colours.Length,phase);
                        if(!pixels.SequenceEqual(live.Colours))sdk.Set(live,pixels);
                        last[z.Key]=pixels;
                    }
                    stop.WaitHandle.WaitOne(Math.Max(1,66-(int)((watch.Elapsed.TotalSeconds-now)*1000)));
                }
            } finally {restored=Restore();}
        }
        return restored;
    }
}
