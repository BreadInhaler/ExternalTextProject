using UnityEngine;
[CreateAssetMenu(fileName = "HealItem",menuName = "Item/HealItem")]
public class HealItem : Item{
    public float amount;
    public override void Use(){
        base.Use();
        Debug.Log(TextResolver.GetTextWithParams("item.heal.use",("amount",amount.ToString())));
    }
}