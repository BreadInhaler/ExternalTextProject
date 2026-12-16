using System.Collections.Generic;
using UnityEngine;

public static class LookUpResources{
    public static Item[] itemsArray;
    public static Dictionary<string,Item> items = new Dictionary<string, Item>();
    public static CharacterData[] chars;
    public static Dictionary<string,CharacterData> charactersData = new Dictionary<string, CharacterData>();
    public static DialogEvent[] eventsArray;
    public static Dictionary<string,DialogEvent> events = new Dictionary<string, DialogEvent>();
    public static void Init(){
        items.Clear();
        charactersData.Clear();
        events.Clear();
        itemsArray = Resources.LoadAll<Item>("Items");
        chars = Resources.LoadAll<CharacterData>("Characters");
        eventsArray = Resources.LoadAll<DialogEvent>("DialogEvents");
        for(int i=0;i<itemsArray.Length;i++) items.Add(itemsArray[i].id,itemsArray[i]);
        for(int i=0;i<chars.Length;i++) charactersData.Add(chars[i].id,chars[i]);
        for(int i=0;i<eventsArray.Length;i++) events.Add(eventsArray[i].id,eventsArray[i]);
    }
    public static Item GetItemById(string id){
        Item it;
        items.TryGetValue(id, out it);
        return it;
    }
    public static CharacterData GetCharacterDataById(string id){
        CharacterData c;
        charactersData.TryGetValue(id, out c);
        return c;
    }
    public static DialogEvent GetDialogEventById(string id){
        DialogEvent d;
        events.TryGetValue(id, out d);
        return d;
    }
    public static Item[] GetItems(){
        return itemsArray;
    }
}