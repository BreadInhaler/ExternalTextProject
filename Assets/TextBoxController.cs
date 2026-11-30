using TMPro;
using UnityEngine;
public static class TextBoxController{
    public static GameObject textBox;
    public static TextMeshPro tmp;
    public static SpriteRenderer portrait;
    public static void Init(GameObject obj){
        textBox = obj;
        tmp=textBox.GetComponentInChildren<TextMeshPro>();
    }
    public static void SetText(string text){
        tmp.text = text;
        return;
    }
    public static void SetProtrait(Sprite sprite){
        portrait.sprite = sprite;
    }
}