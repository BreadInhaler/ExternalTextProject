using UnityEngine;

public class TextTest : MonoBehaviour{
    public GameObject textBox;
    void Start(){
        TextLoader.InitializeLanguage("eng");
        TextBoxController.Init(textBox);
        Debug.Log(TextLoader.GetText("menu.play"));   //should print: Play
        Debug.Log(TextLoader.GetText("menu.quit"));   //should print: [missing: menu.nope]
        Debug.Log(TextLoader.GetText("test.tag"));                          //Hello Play!
        Debug.Log(TextLoader.GetText("test.local", ("damage", "25")));      //You dealt 25 damage
        Debug.Log(TextLoader.GetText("test.unknown"));                      //This stays [as is]
        TextBoxController.SetText(TextLoader.GetText("menu.quit"));
    }
}