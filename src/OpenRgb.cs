using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Security.Cryptography;

class Output {
    public int Device, Index;
    public string Name, Controller, Mode, Key;
    public uint[] Colours;
    public bool Ready { get {return Mode=="Direct" && Colours.Length>0 && Colours.Length<=4096;} }
    public override string ToString() {
        return Controller+" / "+Name+"  ·  "+Colours.Length+" LEDs  ·  "+Mode;
    }
}

// OpenRGB SDK version 1. Only issue zone colour updates, never change modes or sizes.
sealed class OpenRgb : ZoneLink {
    readonly TcpClient client=new TcpClient();
    readonly BinaryReader reader;
    readonly BinaryWriter writer;
    public OpenRgb() {
        try {
            client.SendTimeout=client.ReceiveTimeout=1500;
            client.Connect(System.Net.IPAddress.Loopback,6742);
            reader=new BinaryReader(client.GetStream());writer=new BinaryWriter(client.GetStream());
            if(Ask(0,40,BitConverter.GetBytes(1)).ReadInt32()<1) throw new IOException("SDK protocol 1 required.");
            Send(0,50,Encoding.ASCII.GetBytes("Custom-RGB\0"));
        } catch {Dispose();throw;}
    }
    public void Dispose() {client.Close();}
    void Send(int device,int opcode,byte[] payload) {
        writer.Write(0x4247524F);writer.Write(device);writer.Write(opcode);writer.Write(payload.Length);writer.Write(payload);
    }
    BinaryReader Ask(int device,int opcode,byte[] payload) {
        Send(device,opcode,payload);
        if(reader.ReadInt32()!=0x4247524F || reader.ReadInt32()!=device || reader.ReadInt32()!=opcode)
            throw new IOException("Controller list changed. Refresh outputs.");
        int length=reader.ReadInt32();
        if(length<4 || length>4194304) throw new InvalidDataException();
        return new BinaryReader(new MemoryStream(Bytes(reader,length)));
    }
    static byte[] Bytes(BinaryReader r,int n) {
        byte[] b=r.ReadBytes(n);
        if(b.Length!=n) throw new EndOfStreamException("Read "+n+" at "+(r.BaseStream.Position-b.Length)+" of "+r.BaseStream.Length);
        return b;
    }
    static string Text(BinaryReader r) {return Encoding.UTF8.GetString(Bytes(r,r.ReadUInt16())).TrimEnd('\0');}
    public List<Output> List() {
        int count=Ask(0,0,new byte[0]).ReadInt32();
        if(count<0 || count>128) throw new InvalidDataException();
        var all=new List<Output>();
        for(int i=0;i<count;i++) all.AddRange(Read(i));
        return all;
    }
    public List<Output> Read(int device) {
        var r=Ask(device,1,BitConverter.GetBytes(1));
        try{return Decode(device,r);} catch(Exception ex){throw new IOException("Device "+device,ex);}
    }
    internal static List<Output> Decode(int device,BinaryReader r) {
        if(r.ReadInt32()!=r.BaseStream.Length) throw new InvalidDataException("Incomplete controller data.");
        r.ReadInt32();
        string name=Text(r),vendor=Text(r);
        Text(r);Text(r);
        string identity=vendor+"\n"+name+"\n"+Text(r)+"\n"+Text(r);
        int modes=r.ReadUInt16(),active=r.ReadInt32();
        string mode="Unknown";
        for(int i=0;i<modes;i++) {
            string m=Text(r); if(i==active) mode=m;
            Bytes(r,36);int n=r.ReadUInt16();
            Bytes(r,4*n);
        }
        int zones=r.ReadUInt16(),total=0;
        var result=new List<Output>();
        for(int i=0;i<zones;i++) {
            string zone=Text(r);Bytes(r,12);
            int count=r.ReadInt32();
            if(count<0 || count>65535-total) throw new InvalidDataException();
            total+=count;
            Bytes(r,r.ReadUInt16());
            string key;
            using(var hash=SHA256.Create())
                key=Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(identity+"\n"+i+"\n"+zone+"\n"+count)));
            result.Add(new Output{Controller=name,Device=device,Index=i,Name=zone,Key=key,Mode=mode,Colours=new uint[count]});
        }
        int leds=r.ReadUInt16();
        for(int i=0;i<leds;i++){Text(r);r.ReadInt32();}
        if(r.ReadUInt16()!=total || leds!=total) throw new InvalidDataException("Inconsistent zone sizes.");
        foreach(var zone in result)
            for(int i=0;i<zone.Colours.Length;i++) zone.Colours[i]=r.ReadUInt32();
        return result;
    }
    public void Set(Output zone,uint[] values) {
        if(!zone.Ready || values.Length!=zone.Colours.Length) throw new InvalidOperationException();
        using(var buf=new MemoryStream()) using(var w=new BinaryWriter(buf)) {
            w.Write(10+values.Length*4);w.Write(zone.Index);w.Write((ushort)values.Length);
            foreach(var v in values) w.Write(v);
            Send(zone.Device,1051,buf.ToArray());
        }
    }
}
