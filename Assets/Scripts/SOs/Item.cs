using UnityEngine;
public abstract class Item : ScriptableObject{
    public string id;
    public Sprite icon;
    public int cost;
    public string gameName => TextResolver.GetText("item."+id+".name");
    public virtual string smallDescription => TextResolver.GetText("item."+id+".smalldescription");
    public string description => TextResolver.GetText("item."+id+".description");
    public virtual void Use(){
        Debug.Log(TextResolver.GetTextWithParams("item.use",("item",gameName)));
    }
}