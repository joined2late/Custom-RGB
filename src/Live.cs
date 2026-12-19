using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

// A frame is keyed by controller identity and zone, never by a cached device index.
class Frame : Dictionary<string,uint[]> {
    public Frame() {}
    public Frame(IEnumerable<Output> outputs) {
        foreach(var z in outputs) Add(z.Key,z.Colours.ToArray());
    }
    public static Frame Solid(IEnumerable<Output> outputs, uint colour) {
        var result=new Frame();
        foreach(var z in outputs)result.Add(z.Key,Enumerable.Repeat(colour,z.Colours.Length).ToArray());
        return result;
    }
    public static uint Colour(string hex,int brightness) {
        uint rgb=Convert.ToUInt32(hex.TrimStart('#'),16);
        uint level=(uint)Math.Max(0,Math.Min(100,brightness));
        return (((rgb>>16)*level+50)/100) | ((((rgb>>8&255)*level+50)/100)<<8) | ((((rgb&255)*level+50)/100)<<16);
    }
    public static string Hex(uint v) {
        return String.Format("#{0:X2}{1:X2}{2:X2}",v&255,v>>8&255,v>>16&255);
    }
    public static Output Match(List<Output> all,string key,int length) {
        var matches=all.Where(x=>x.Key==key).ToArray();
        if(matches.Length!=1 || !matches[0].Ready || matches[0].Colours.Length!=length)
            throw new IOException("Output changed or unavailable. Refresh and select the zone again.");
        return matches[0];
    }
    public void Verify(List<Output> all) {
        foreach(var item in this)
            if(!Match(all,item.Key,item.Value.Length).Colours.SequenceEqual(item.Value))
                throw new IOException("OpenRGB reported different colours. Check competing effects.");
    }
    public Frame Apply(ZoneLink sdk,out List<Output> after,int led=-1) {
        var before=sdk.List();
        var previous=new Frame(Keys.Select(k=>Match(before,k,this[k].Length)));
        if(led>=0) {
            if(Count!=1 || led>=previous.Values.Single().Length)throw new InvalidOperationException("Select one available LED.");
            string key=Keys.Single();
            uint value=this[key][led];
            this[key]=previous[key].ToArray();this[key][led]=value;
        }
        var rollback=new Frame();
        try {
            foreach(var item in this) {
                var zone=Match(sdk.List(),item.Key,item.Value.Length);
                if(zone.Colours.SequenceEqual(item.Value))continue;
                rollback.Add(item.Key,previous[item.Key]);
                sdk.Set(zone,item.Value);
            }
            after=sdk.List();Verify(after);
            return previous;
        } catch(Exception error) {
            try {
                foreach(var item in rollback)
                    sdk.Set(Match(sdk.List(),item.Key,item.Value.Length),item.Value);
                rollback.Verify(sdk.List());
            } catch {throw new IOException("Connection lost. Restoration unconfirmed. Check OpenRGB.",error);}
            throw;
        }
    }
}
