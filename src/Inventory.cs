using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Reflection;

public class Part {
    public string id, type, model;
    public string hex = "#9866FF";
    public int brightness = 85;
    public bool lighting;
}

public class Mapping {
    public string name="";
    public List<string> parts=new List<string>();
}

public class Inventory {
    public Dictionary<string,string> baseColours=new Dictionary<string,string>();
    public Dictionary<string,int> levels=new Dictionary<string,int>();
    public List<string> favourites=new List<string>();
    public Dictionary<string,Mapping> outputs=new Dictionary<string,Mapping>();
    public string type = "desktop", theme = "System";
    public List<Part> parts = new List<Part>();
    static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

    public static Stream Asset(string name) {
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
    }

    public static Inventory Reference() {
        using (var reader = new StreamReader(Asset("parts"))) {
            var pc = Json.Deserialize<Inventory>(reader.ReadToEnd());
            foreach (var p in pc.parts)
                p.lighting = new[]{"case","memory","gpu","cooler"}.Contains(p.type);
            return pc;
        }
    }

    public Part Add(string kind, string name, bool rgb) {
        var p = new Part { id = Guid.NewGuid().ToString("N"), type = kind, model = name, lighting = rgb };
        parts.Add(p);
        return p;
    }

    public static Inventory Load(string path) {
        var pc = Json.Deserialize<Inventory>(File.ReadAllText(path));
        if (pc == null || pc.parts == null || pc.parts.Any(p => p == null ||
            String.IsNullOrWhiteSpace(p.model) || String.IsNullOrEmpty(p.type) || String.IsNullOrEmpty(p.id) ||
            !System.Text.RegularExpressions.Regex.IsMatch(p.hex ?? "", "^#[0-9a-fA-F]{6}$") ||
            p.brightness < 0 || p.brightness > 100) ||
            pc.parts.Select(p => p.id).Distinct().Count() != pc.parts.Count)
            throw new InvalidDataException("Invalid inventory");
        return pc;
    }

    public void Save(string path) {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string tmp = path + ".tmp";
        File.WriteAllText(tmp, Json.Serialize(this));
        if (File.Exists(path)) File.Replace(tmp, path, path + ".bak");
        else File.Move(tmp, path);
    }
}
