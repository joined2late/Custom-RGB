using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

sealed class ZoneTests : ZoneLink {
    readonly uint[] original={0x00010203,0x00040506};
    uint[] state;
    int writes;
    bool disconnect;
    CancellationTokenSource stop;
    public void Dispose(){}
    public List<Output> List(){
        if(disconnect && writes>0)throw new IOException("Offline");
        return new List<Output>{
            new Output{Device=0,Key="test",Mode="Direct",Colours=state.ToArray()},
            new Output{Device=0,Index=1,Key="other",Mode="Direct",Colours=new uint[]{42}},
            new Output{Device=0,Index=2,Key="blocked",Mode="Static",Colours=new uint[]{43}},
            new Output{Device=0,Index=3,Key="empty",Mode="Direct",Colours=new uint[0]}
        };
    }
    public void Set(Output zone,uint[] values) {
        if(zone.Key!="test")throw new Exception("Unrelated output");
        state=values.ToArray();writes++;
        if(stop!=null)stop.Cancel();
    }
    public void Run() {
        state=original.ToArray();
        var id=new Identification(()=>this);
        var all=List();
        foreach(var z in all.Skip(2)){
            try {id.Run(z,false,CancellationToken.None,1);throw new Exception("Invalid zone accepted");}
            catch(IOException){}
        }
        id.Run(all[0],false,CancellationToken.None,1);
        if(writes!=5 || !state.SequenceEqual(original))throw new Exception("Pulse restore");
        stop=new CancellationTokenSource();
        id.Run(all[0],false,stop.Token,1);
        if(writes!=7 || !state.SequenceEqual(original))throw new Exception("Cancel restore");
        stop.Dispose();stop=null;
        writes=0;disconnect=true;
        try {id.Run(all[0],true,CancellationToken.None,1);throw new Exception("Missed disconnect");}
        catch(IOException){}
        if(id.Pending==null || writes!=1)throw new Exception("Lost snapshot");
        disconnect=false;
        id.Restore();
        if(!state.SequenceEqual(original) || id.Pending!=null)throw new Exception("Recovery failed");
    }
}
