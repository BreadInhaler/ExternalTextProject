using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework.Constraints;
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
        ResetNav();
    }
    public void ResetNav(){
        ButtonNavigator.instance.Activate(GetComponentInChildren<CustomButton>());
        print(gameObject.name+" has "+GetComponentsInChildren<CustomButton>().Count()+" buttons");
    }
    public void Show(){
        gameObject.SetActive(true);
        // If your navigation script has a "select this button" method,
        // call it here to focus the first button of this screen.
        ResetNav();
    }

    public void Hide(){
        //Debug.Log("Hiding " + screenName + "\n" + System.Environment.StackTrace);
        gameObject.SetActive(false);
        ButtonNavigator.instance.Deactivate();
    }
}
