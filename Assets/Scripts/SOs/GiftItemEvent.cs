using UnityEngine;

[CreateAssetMenu(fileName = "GiftItemEvent", menuName = "DialogEvent/Give Item")]
public class GiftItemEvent : DialogEvent{
    public Item item;
    public int amount = 1;

    public override void Execute(){
        Debug.Log(TextResolver.GetTextWithParams("item.give",("item",item.id),("amount",amount.ToString())));
        //Inventory.Add(item.id, amount);   //your inventory call
    }
}