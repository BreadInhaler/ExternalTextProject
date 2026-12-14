using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;
public static class DialogBoxController{
    public static GameObject dialogBox;
    public static GameObject nameBox;
    public static TextMeshPro nameText;
    public static TextMeshPro bodyText;
    public static SpriteRenderer portrait;
    public static GameObject portraitObj;
    public static Typewriter typewriter;

    private static List<string> lines;
    private static int index;

    private static string currentSpeaker = "";
    private static string currentCharId = "empty";
    private static string currentEmotion = "neutral";
    public static void Init(GameObject dialogObj,GameObject nameObj,GameObject portObj){
        dialogBox = dialogObj;
        nameBox = nameObj;
        portraitObj=portObj;
        typewriter=dialogBox.GetComponent<Typewriter>();
        TextMeshPro[] texts = dialogBox.GetComponentsInChildren<TextMeshPro>();
        bodyText=texts[0];
        nameText=texts[1];
        portrait=portraitObj.GetComponentsInChildren<SpriteRenderer>()[1];
    }
    public static void StartDialogue(string baseKey, string speakerId = null){
        lines = TextResolver.GetSequence(baseKey);
        if(lines.Count == 0){ Debug.LogWarning("No dialogue for " + baseKey); return; }
        currentSpeaker = speakerId ?? "";   //reset at the start of every sequence
        currentCharId = "empty";
        currentEmotion = "neutral";
        index = 0;
        ShowLine();
    }

    public static void Next(){ //call this on click
        //Debug.Log("went to the next line");
        if(typewriter.IsDone==false){
            typewriter.Skip();
            return;
        }
        index++;
        if(index >= lines.Count){ 
            dialogBox.SetActive(false); 
            return; 
        }
        ShowLine();
    }

    private static void ShowLine(){
        string raw = lines[index];

        Match m = Regex.Match(raw, @"^\{speaker:([^}]*)\}");
        if(m.Success){
            currentSpeaker = m.Groups[1].Value; //only changes when a tag is there
            raw = raw.Substring(m.Length);
        }

        Match pm = Regex.Match(raw, @"^\{portrait:(\w+):(\w+)\}");
        if(pm.Success){
            currentCharId = pm.Groups[1].Value;
            currentEmotion = pm.Groups[2].Value;
            raw = raw.Substring(pm.Length);
        }

        //draw from the stored state, whether or not this line had tags
        if(string.IsNullOrEmpty(currentSpeaker)){
            nameBox.SetActive(false);
        }else{
            nameBox.SetActive(true);
            nameText.text = currentSpeaker;
        }

        if(currentCharId == "empty"){
            portraitObj.SetActive(false);
        }else{
            CharacterData c = LookUpResources.GetCharacterDataById(currentCharId);
            if(c != null){
                portraitObj.SetActive(true);
                portrait.sprite = c.GetPortrait(currentEmotion);
            }else{
                Debug.LogWarning("Unknown character id: " + currentCharId);
                portraitObj.SetActive(false);
            }
        }

        typewriter.Begin(raw);
    }
}