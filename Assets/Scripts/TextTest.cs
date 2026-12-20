using UnityEngine;
using UnityEngine.InputSystem;

public class TextTest : MonoBehaviour{
    public GameObject textBox;
    private InputHandler handler;
    void Start(){
        handler = InputHandler.instance;
        handler.submitAction = InputSystem.actions.FindAction("Submit");
        handler.interactAction = InputSystem.actions.FindAction("Interact");
        handler.interactAction.Enable();
        handler.submitAction.Enable();
        TextSystem.InitializeLanguage("eng");
        LookUpResources.Init();
        DialogBoxController.Init(textBox);
        //Debug.Log(TextResolver.GetText("menu.play"));   //should print: Play
        //Debug.Log(TextResolver.GetText("menu.quit"));   //should print: [missing: menu.nope]
        //Debug.Log(TextResolver.GetText("test.tag"));                          //Hello Play!
        //Debug.Log(TextResolver.GetTextWithParams("test.local", ("damage", "25")));      //You dealt 25 damage
        //Debug.Log(TextResolver.GetText("test.unknown"));                      //This stays [as is]
        DialogBoxController.StartDialogue("dialog.smith");
        //Debug.Log(Application.persistentDataPath);
        //Debug.Log(TextResolver.GetText("dialog.vendor.smith.p1"));
    }
    public void Update(){
        if(!MenuRouter.IsOpen) if(handler.submitAction.WasPressedThisFrame()) DialogBoxController.Next();
    }
}