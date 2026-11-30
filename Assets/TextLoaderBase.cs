using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System;
using System.Text.RegularExpressions;
public static class TextLoader{
    private const string DEFAULTLANG = "eng";
    private const string LANGFOLDER = "Lang";
    private static string selectedLang = DEFAULTLANG;
    private static Dictionary<string,string> current = new Dictionary<string,string>(); //contains all strings from the file
    private static Dictionary<string,string> fallback = new Dictionary<string,string>(); //fallback in case the main one fails
    private static string folderPath = "";
    public static Func<string,string> DataResolver; //leave empty for now, used later for gold, items, etc.
    public static void InitializeLanguage(string lang){
        folderPath = Path.Combine(Application.streamingAssetsPath, LANGFOLDER);
        selectedLang = lang;
        fallback = Load(DEFAULTLANG);
        if(lang == DEFAULTLANG) current = fallback;
        else current = Load(lang);
    }
    public static string GetText(string key, params (string name, string value)[] locals){
        string text = Lookup(key);
        Dictionary<string,string> l = null;
        if(locals.Length > 0){
            l = new Dictionary<string,string>();
            for(int i=0;i<locals.Length;i++) l[locals[i].name] = locals[i].value;
        }
        return Resolve(text, 0, l);
    }
    private static string Lookup(string key){
        string value;
        if (current.TryGetValue(key, out value) && !string.IsNullOrEmpty(value)) return value;
        if (fallback.TryGetValue(key, out value) && !string.IsNullOrEmpty(value)) return value;
        return "[missing: " + key + "]";
    }
    public static string[] GetAvailableLanguages(){
        string[] defaultLanguages = new string[1];
        defaultLanguages[0] = DEFAULTLANG;
        if (!Directory.Exists(folderPath)) return defaultLanguages;
        return Directory.GetFiles(folderPath, "*.json").Select(Path.GetFileNameWithoutExtension).ToArray();
    }
    private static bool Exists(string key){
        string value;
        return (current.TryGetValue(key, out value) && !string.IsNullOrEmpty(value)) || (fallback.TryGetValue(key, out value) && !string.IsNullOrEmpty(value));
    }

    private static string Resolve(string text, int depth, Dictionary<string,string> locals){
        if(depth > 5) return text; //stops infinite loops like a -> [b] -> [a]
        return Regex.Replace(text, @"\[([^\[\]]+)\]", match => {
            string tag = match.Groups[1].Value;
            string v;
            if(locals != null && locals.TryGetValue(tag, out v)) return v;  //1. values passed by the caller
            if(Exists(tag)) return Resolve(Lookup(tag), depth + 1, locals); //2. other text keys
            if(DataResolver != null){                                       //3. game data
                v = DataResolver(tag);
                if(v != null) return v;
            }
            return match.Value; //unknown tag, left as plain text
        });
    }
    private static Dictionary<string,string> Load(string lang){
        Dictionary<string,string> result = new Dictionary<string,string>();
        string path = Path.Combine(folderPath, lang + ".json");
        try{
            if(File.Exists(path) == false){
                Debug.LogWarning("Language file not found: " + path);
                return result;
            }
            LangFile file = JsonUtility.FromJson<LangFile>(File.ReadAllText(path));
            if(file == null || file.entries == null) return result;
            for(int i=0;i<file.entries.Count;i++) result[file.entries[i].key] = file.entries[i].value;
        }catch(Exception e){
            Debug.LogError("Failed to load " + path + ": " + e.Message);
        }
        return result;
    }
    
}
[System.Serializable]
public class LangFile{
    public string name;
    public List<LangEntry> entries;
}

[System.Serializable]
public class LangEntry{
    public string key;
    public string value;
}