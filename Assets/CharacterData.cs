using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Character",menuName = "Character")]
public class CharacterData : ScriptableObject{
    public string id;
    public List<Portrait> portraits = new List<Portrait>();
    public Sprite GetPortrait(string emotion){
        for(byte i=0;i<portraits.Count;i++) if(portraits[i].emotion==emotion) return portraits[i].sprite;
        Debug.Log("No protrait "+emotion+" for "+id);
        return (portraits.Count>0)?portraits[0].sprite:null;
    }
}
[System.Serializable]
public class Portrait{
    public string emotion;
    public Sprite sprite;
}