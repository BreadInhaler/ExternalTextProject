using UnityEngine;
using UnityEngine.InputSystem;

public class TextTest : MonoBehaviour{
    public GameObject textBox;
    void Start(){
        TextSystem.InitializeLanguage("eng");
        LookUpResources.Init();
        DialogBoxController.Init(textBox);
        //Debug.Log(TextResolver.GetText("menu.play"));   //should print: Play
        //Debug.Log(TextResolver.GetText("menu.quit"));   //should print: [missing: menu.nope]
        //Debug.Log(TextResolver.GetText("test.tag"));                          //Hello Play!
        //Debug.Log(TextResolver.GetTextWithParams("test.local", ("damage", "25")));      //You dealt 25 damage
        //Debug.Log(TextResolver.GetText("test.unknown"));                      //This stays [as is]
        DialogBoxController.StartDialogue("dialog.smith");
        //Debug.Log(TextResolver.GetText("dialog.vendor.smith.p1"));
    }
    public void Update(){
        if(Keyboard.current.anyKey.wasPressedThisFrame) DialogBoxController.Next();
        //if(Keyboard.current.anyKey.wasPressedThisFrame) LookUpResources.GetItemById("apple").Use();
    }
}