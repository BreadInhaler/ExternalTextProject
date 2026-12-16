using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class TextResolver{
    public static Func<string,string> DataResolver; //leave empty for now, used later for gold, items, etc.

    public static string GetText(string key){
        string text;
        if(!TextSystem.TryGet(key, out text)) return "[missing: " + key + "]";
        Dictionary<string,string> l = null;
        return Resolve(text, 0, l);
    }
    public static string GetTextWithParams(string key, params (string name, string value)[] locals){
        string text;
        if(!TextSystem.TryGet(key, out text)) return "[missing: " + key + "]";
        Dictionary<string,string> l = null;
        if(locals==null && locals.Length > 0){
            l = new Dictionary<string,string>();
            for(int i=0;i<locals.Length;i++) l[locals[i].name] = locals[i].value;
        }
        return Resolve(text, 0, l);
    }

    public static List<string> GetSequence(string baseKey){
        List<string> lines = new List<string>();
        string raw;
        int i = 1;
        while(TextSystem.TryGet(baseKey + ".p" + i, out raw)){
            lines.Add(GetText(baseKey + ".p" + i));
            i++;
        }
        return lines;
    }

    private static string Resolve(string text, int depth, Dictionary<string,string> locals){
        if(depth > 5) return text; //stops infinite loops like a -> [b] -> [a]
        return Regex.Replace(text, @"\[([^\[\]]+)\]", match => {
            string tag = match.Groups[1].Value;
            string v;
            if(locals != null && locals.TryGetValue(tag, out v)) return v;           //1. values passed by the caller
            if(TextSystem.TryGet(tag, out v)) return Resolve(v, depth + 1, locals);   //2. other text keys
            if(DataResolver != null){                                                 //3. game data
                v = DataResolver(tag);
                if(v != null) return v;
            }
            return match.Value; //unknown tag, left as plain text
        });
    }
    /*
    static string ResolveData(string tag){
        string[] p = tag.Split('.');
        if(tag == "player.gold") return Player.gold.ToString("N0");
        if(p.Length == 3 && p[0] == "npc" && p[2] == "gold"){
            Npc n = NpcDB.Get(p[1]); //however you find an NPC by id
            if(n != null) return n.gold.ToString("N0");
        }
        return null; //not mine, the tag stays as plain text
    }
    */
}