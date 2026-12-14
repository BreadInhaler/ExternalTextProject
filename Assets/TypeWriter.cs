using TMPro;
using UnityEngine;

public class Typewriter : MonoBehaviour{
    public TextMeshPro target;
    public float charsPerSecond = 40;
    public float commaPause = 0.15f;  //extra seconds after , ; :
    public float periodPause = 0.35f; //extra seconds after . ! ?

    private float shown = 0; //float, so slow speeds work too
    private int total = 0;
    private float timer = 0; //time left to wait before the next character

    public bool IsDone => shown >= total;

    public void Begin(string text){
        target.text = text;
        target.ForceMeshUpdate(); //makes TMP count the characters now, not next frame
        total = target.textInfo.characterCount; //doesn't count tags like <b>
        shown = 0;
        timer = 0;
        target.maxVisibleCharacters = 0;
    }

    public void Skip(){
        shown = total;
        target.maxVisibleCharacters = total;
    }

    void Update(){
        if(IsDone) return;
        timer-=Time.deltaTime;
        while(timer <= 0 && shown < total){
            shown++; //reveal one more character
            timer += 1f / charsPerSecond + PauseAfter((int)shown - 1);
        }
        target.maxVisibleCharacters = (int)shown;
        /*
        shown += charsPerSecond * Time.deltaTime;
        target.maxVisibleCharacters = Mathf.Min((int)shown, total);
        */
    }
    //extra wait after the character at this index
    private float PauseAfter(int index){
        TMP_CharacterInfo[] chars = target.textInfo.characterInfo;
        char c = chars[index].character;

        //only pause at the end of a word, so "3.5", "e.g." and "..." don't stall on every symbol
        bool endOfWord = index + 1 >= total || char.IsWhiteSpace(chars[index + 1].character);
        if(!endOfWord) return 0;

        if(c == ',' || c == ';' || c == ':' || c == '、') return commaPause;
        if(c == '.' || c == '!' || c == '?' || c == '。') return periodPause;
        return 0;
    }
}