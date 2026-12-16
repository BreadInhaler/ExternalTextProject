using UnityEngine;
public abstract class DialogEvent : ScriptableObject{
    public string id;                  //"gift_apple", matches {event:gift_apple}
    public abstract void Execute();    //every child must write its own
}