using System.Collections.Generic;
using UnityEngine;

public static class LookUpResources{
    public static Item[] itemsArray;
    public static Dictionary<string,Item> items = new Dictionary<string, Item>();
    public static CharacterData[] chars;
    public static Dictionary<string,CharacterData> charactersData = new Dictionary<string, CharacterData>();
    public static void Init(){
        items.Clear();
        charactersData.Clear();
        itemsArray = Resources.LoadAll<Item>("Items");
        chars = Resources.LoadAll<CharacterData>("Characters");
        for(int i=0;i<itemsArray.Length;i++) items.Add(itemsArray[i].id,itemsArray[i]);
        for(int i=0;i<chars.Length;i++) charactersData.Add(chars[i].id,chars[i]);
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
    public static Item[] GetItems(){
        return itemsArray;
    }
}