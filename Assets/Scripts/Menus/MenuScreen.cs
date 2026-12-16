using System;
using UnityEngine;

// Put this on the root GameObject of one menu page.
public class MenuScreen : MonoBehaviour{
    public string screenName;   // "Main", "Settings", ...

    public bool overlay;

    // Fires when the screen is freshly opened (not when returning via Back).
    // The argument is whatever was passed to MenuRouter.Open, or null.
    public event Action<string> Opened;

    public void Open(string arg){
        gameObject.SetActive(true);   // runs Awake/OnEnable first if needed
        Opened?.Invoke(arg);
    }
    public void Show(){
        gameObject.SetActive(true);
        // If your navigation script has a "select this button" method,
        // call it here to focus the first button of this screen.
    }

    public void Hide(){
        gameObject.SetActive(false);
    }
}
