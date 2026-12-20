using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System;
public static class DialogBoxController{
    private static GameObject dialogBox;
    private static TextMeshPro nameText;
    private static SpriteRenderer portrait;
    private static Typewriter typewriter;
    private static Animator portraitAnimator; //assign it in your setup script

    private static List<string> lines;
    private static int index;

    private static string currentSpeaker = "";
    private static string currentCharId = "empty";
    private static string currentEmotion = "neutral";

    private static List<int> stopPositions = new List<int>();
    private static List<string> stopChars = new List<string>();
    private static List<string> stopEmotions = new List<string>();

    private static string currentBase;
    private static List<string> options = new List<string>();
    private static bool choosing = false;
    private static int lastChoiceFrame = -1;

    public static Action<List<string>> OnChoicesShown;
    public static Action OnChoicesHidden;

    private static bool paused;
    private static List<string> lineEvents = new List<string>();

    public static void Init(GameObject dialogObj){
        dialogBox = dialogObj;
        typewriter=dialogBox.GetComponent<Typewriter>();
        TextMeshPro[] texts = dialogBox.GetComponentsInChildren<TextMeshPro>();
        nameText=texts[1];
        portrait=dialogBox.transform.gameObject.GetComponentsInChildren<SpriteRenderer>()[1];
        portraitAnimator=portrait.GetComponent<Animator>();
        portraitAnimator.speed=0.5f;
        typewriter.OnStop = ApplyStop;
        paused = false;
    }
    private static void Play(string baseKey){ //example [menu.play] = Play
        currentBase = baseKey;
        lines = TextResolver.GetSequence(baseKey);
        index = 0;
        if(lines.Count == 0){           //no lines: maybe only choices, or it's just the end
            if(!ShowChoices()) Close();
            return;
        }
        ShowLine();
    }
    public static void StartDialogue(string baseKey){
        lines = TextResolver.GetSequence(baseKey);
        if(lines.Count == 0){ Debug.LogWarning("No dialogue for " + baseKey); return; }
        currentSpeaker="";
        currentCharId = "empty";
        currentEmotion = "neutral";
        Play(baseKey);
    }

    public static void Next(){
        //Debug.Log("choosing: "+choosing);
        //Debug.Log("paused: "+paused);
        Debug.Log(lines.Count+"lines");
        if(choosing || paused || Time.frameCount == lastChoiceFrame) return;
        if(!typewriter.IsDone){ typewriter.Skip(); return; }
        FireEvents();            //events run once the player has read the line
        if(paused) return;       //an event (like a shop) asked to hold the dialogue
        Advance();
        index++;
        if(index >= lines.Count){
            if(!ShowChoices()) Close();   //this is the line that has to be here
            return;
        }
        ShowLine();
    }

    private static void Close(){
        choosing = false;
        dialogBox.SetActive(false);
        InputHandler.instance.menuInputs=false;
        InputHandler.instance.SwitchInputs();
    }

    private static bool ShowChoices(){
        options.Clear();
        string raw;
        int i = 1;
        //Debug.Log("looking for choices: " + currentBase + ".c1");
        while(TextSystem.TryGet(currentBase + ".c" + i, out raw)){
            options.Add(TextResolver.GetText(currentBase + ".c" + i)); //resolves [tags] too
            i++;
        }
        //Debug.Log("choices found: " + options.Count);
        if(options.Count == 0) return false;
        choosing = true;
        if(OnChoicesShown != null) OnChoicesShown(options);
        return true;
    }

    //your buttons call this with their number (0, 1, 2...)
    public static void Choose(int i){
        if(!choosing) return;
        choosing = false;
        lastChoiceFrame = Time.frameCount;
        if(OnChoicesHidden != null) OnChoicesHidden();
        Play(currentBase + ".c" + (i + 1)); //the option's key is also its result's base key
    }

    private static void ShowLine(){
        string raw = lines[index];

        Match m = Regex.Match(raw, @"^\{speaker:([^}]*)\}");
        if(m.Success){
            currentSpeaker = m.Groups[1].Value;
            raw = raw.Substring(m.Length);
        }

        // portrait tags can now be anywhere in the line
        stopPositions.Clear(); 
        stopChars.Clear(); 
        stopEmotions.Clear();
        lineEvents.Clear();
        foreach(Match em in Regex.Matches(raw, @"\{event:(\w+)\}")) lineEvents.Add(em.Groups[1].Value);
        raw = Regex.Replace(raw, @"\{event:\w+\}", "");
        if(string.IsNullOrEmpty(currentSpeaker)){
            nameText.transform.parent.gameObject.SetActive(false);
        }else{
            nameText.transform.parent.gameObject.SetActive(true);
            nameText.text = currentSpeaker;
        }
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

        DrawPortrait();
        typewriter.Begin(clean, stopPositions);
        InputHandler.instance.menuInputs=true;
        InputHandler.instance.SwitchInputs();
    }

    // the portrait block you already had, just moved out
    private static void DrawPortrait(){
        if(currentCharId == "empty"){
            portrait.transform.parent.gameObject.SetActive(false);
            return;
        }
        CharacterData c = LookUpResources.GetCharacterDataById(currentCharId);
        if(c != null){
            Sprite s = c.GetPortrait(currentEmotion);
            bool changed = !portrait.transform.parent.gameObject.activeSelf || portrait.sprite != s;
            portrait.transform.parent.gameObject.SetActive(true);
            portrait.sprite = s;
            if(changed) portraitAnimator.SetTrigger("Jump");
        }else{
            Debug.LogWarning("Unknown character id: " + currentCharId);
            portrait.transform.parent.gameObject.SetActive(false);
        }
    }

    // called by the typewriter when it reaches a stop
    private static void ApplyStop(int i){
        currentCharId = stopChars[i];
        currentEmotion = stopEmotions[i];
        DrawPortrait();
    }
    private static void FireEvents(){
        List<string> toRun = new List<string>(lineEvents); //copy, in case an event starts a new dialogue
        lineEvents.Clear();
        for(int i = 0; i < toRun.Count; i++){
            DialogEvent d = LookUpResources.GetDialogEventById(toRun[i]); 
            if(d!=null) d.Execute();
        }
    }

    private static void Advance(){
        index++;
        if(index >= lines.Count){
            if(!ShowChoices()) Close();
            return;
        }
        ShowLine();
    }
    public static void Pause(){ paused = true; }
    public static void Resume(){ paused = false; Advance(); }
}