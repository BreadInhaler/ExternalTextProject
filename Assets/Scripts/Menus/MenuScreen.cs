using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Put this on the root GameObject of one menu page.
public class MenuScreen : MonoBehaviour{
    public string screenName;   // "Main", "Settings", ...

    public bool overlay;
    public bool resetNav=true;

    // Fires when the screen is freshly opened (not when returning via Back).
    // The argument is whatever was passed to MenuRouter.Open, or null.
    public event Action<string> Opened;
    public Dictionary<string,MenuText> menuTexts = new Dictionary<string, MenuText>();

    public bool isOpen;

    public void Open(string arg){
        gameObject.SetActive(true);   // runs Awake/OnEnable first if needed
        Opened?.Invoke(arg);
        if(resetNav)ResetNav();
        isOpen=true;
    }
    void OnEnable(){
        MenuText[] texts = GetComponentsInChildren<MenuText>();
        if(texts.Length==menuTexts.Count) return;
        menuTexts.Clear();
        for(byte i=0;i<texts.Length;i++) menuTexts.Add(texts[i].id,texts[i]);
    }
    public void SetText(string id,string text){
        if(string.IsNullOrEmpty(text)) return;
        if(!menuTexts.TryGetValue(id,out var tmp)) return;
        tmp.GetComponent<TextMeshPro>().SetText(text);
    }
    public void ResetNav(){
        CustomButton firstButton = GetComponentInChildren<CustomButton>();
        if(firstButton==null) ButtonNavigator.instance.Deactivate();
        else{
            ButtonNavigator.instance.Activate(firstButton);
            //print(gameObject.name+" has "+GetComponentsInChildren<CustomButton>().Count()+" buttons");
        }
    }
    public void Show(){
        gameObject.SetActive(true);
        // If your navigation script has a "select this button" method,
        // call it here to focus the first button of this screen.
        if(resetNav)ResetNav();
    }

    public void Hide(){
        //Debug.Log("Hiding " + screenName + "\n" + System.Environment.StackTrace);
        gameObject.SetActive(false);
        if(ButtonNavigator.instance!=null)ButtonNavigator.instance.Deactivate();
        isOpen=false;
    }
}
