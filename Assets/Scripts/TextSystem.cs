using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System;

public static class TextSystem{
    private const string DEFAULTLANG = "eng";
    private const string LANGFOLDER = "Lang";
    private static string selectedLang = DEFAULTLANG;
    private static Dictionary<string,string> current = new Dictionary<string,string>(); //contains all strings from the file
    private static Dictionary<string,string> fallback = new Dictionary<string,string>(); //fallback in case the main one fails
    private static string folderPath = "";

    public static void InitializeLanguage(string lang){
        folderPath = Path.Combine(Application.streamingAssetsPath, LANGFOLDER);
        selectedLang = lang;
        fallback = Load(DEFAULTLANG);
        if(lang == DEFAULTLANG) current = fallback;
        else current = Load(lang);
    }

    //gives the raw text of a key (selected language first, then fallback). false if neither has it
    public static bool TryGet(string key, out string value){
        if (current.TryGetValue(key, out value) && !string.IsNullOrEmpty(value)) return true;
        if (fallback.TryGetValue(key, out value) && !string.IsNullOrEmpty(value)) return true;
        value = null;
        return false;
    }

    public static string[] GetAvailableLanguages(){
        string[] defaultLanguages = new string[1];
        defaultLanguages[0] = DEFAULTLANG;
        if (!Directory.Exists(folderPath)) return defaultLanguages;
        return Directory.GetFiles(folderPath, "*.json").Select(Path.GetFileNameWithoutExtension).ToArray();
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