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
    public static Animator portraitAnimator; //assign it in your setup script

    private static List<string> lines;
    private static int index;

    private static string currentSpeaker = "";
    private static string currentCharId = "empty";
    private static string currentEmotion = "neutral";

    private static List<int> stopPositions = new List<int>();
    private static List<string> stopChars = new List<string>();
    private static List<string> stopEmotions = new List<string>();
    public static void Init(GameObject dialogObj,GameObject nameObj,GameObject portObj){
        dialogBox = dialogObj;
        nameBox = nameObj;
        portraitObj=portObj;
        typewriter=dialogBox.GetComponent<Typewriter>();
        TextMeshPro[] texts = dialogBox.GetComponentsInChildren<TextMeshPro>();
        bodyText=texts[0];
        nameText=texts[1];
        portrait=portraitObj.GetComponentsInChildren<SpriteRenderer>()[1];
        portraitAnimator=portrait.GetComponent<Animator>();
        portraitAnimator.speed=0.5f;
        typewriter.OnStop = ApplyStop;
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
            currentSpeaker = m.Groups[1].Value;
            raw = raw.Substring(m.Length);
        }

        // portrait tags can now be anywhere in the line
        stopPositions.Clear(); stopChars.Clear(); stopEmotions.Clear();
        string clean = "";
        int last = 0;
        foreach(Match pm in Regex.Matches(raw, @"\{portrait:(\w+):(\w+)\}")){
            clean += raw.Substring(last, pm.Index - last);
            int pos = Regex.Replace(clean, "<[^>]*>", "").Length; // visible chars so far (ignores <b> etc.)
            if(pos == 0){                       // at the very start: apply now, like before
                currentCharId = pm.Groups[1].Value;
                currentEmotion = pm.Groups[2].Value;
            }else{                              // mid-line: remember it for the typewriter
                stopPositions.Add(pos);
                stopChars.Add(pm.Groups[1].Value);
                stopEmotions.Add(pm.Groups[2].Value);
            }
            last = pm.Index + pm.Length;
        }
        clean += raw.Substring(last);

        if(string.IsNullOrEmpty(currentSpeaker)){
            nameBox.SetActive(false);
        }else{
            nameBox.SetActive(true);
            nameText.text = currentSpeaker;
        }

        DrawPortrait();
        typewriter.Begin(clean, stopPositions);
    }

    // the portrait block you already had, just moved out
    private static void DrawPortrait(){
        if(currentCharId == "empty"){
            portraitObj.SetActive(false);
            return;
        }
        CharacterData c = LookUpResources.GetCharacterDataById(currentCharId);
        if(c != null){
            Sprite s = c.GetPortrait(currentEmotion);
            bool changed = !portraitObj.activeSelf || portrait.sprite != s;
            portraitObj.SetActive(true);
            portrait.sprite = s;
            if(changed) portraitAnimator.SetTrigger("Jump");
        }else{
            Debug.LogWarning("Unknown character id: " + currentCharId);
            portraitObj.SetActive(false);
        }
    }

    // called by the typewriter when it reaches a stop
    private static void ApplyStop(int i){
        currentCharId = stopChars[i];
        currentEmotion = stopEmotions[i];
        DrawPortrait();
    }
}