using UnityEngine;
using UnityEngine.InputSystem;

public class TextTest : MonoBehaviour{
    public GameObject textBox;
    public GameObject nameBox;
    public GameObject portraitBox;
    void Start(){
        TextSystem.InitializeLanguage("eng");
        LookUpResources.Init();
        DialogBoxController.Init(textBox,nameBox,portraitBox);
        Debug.Log(TextResolver.GetText("menu.play"));   //should print: Play
        Debug.Log(TextResolver.GetText("menu.quit"));   //should print: [missing: menu.nope]
        Debug.Log(TextResolver.GetText("test.tag"));                          //Hello Play!
        Debug.Log(TextResolver.GetText("test.local", ("damage", "25")));      //You dealt 25 damage
        Debug.Log(TextResolver.GetText("test.unknown"));                      //This stays [as is]
        DialogBoxController.StartDialogue("dialog.vendor.smith");
        Debug.Log(TextResolver.GetText("dialog.vendor.smith.p1"));
    }
    public void Update(){
        if(Keyboard.current.anyKey.wasPressedThisFrame) DialogBoxController.Next();
        //if(Keyboard.current.anyKey.wasPressedThisFrame) LookUpResources.GetItemById("apple").Use();
    }
}