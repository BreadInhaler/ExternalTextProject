using UnityEngine;
[CreateAssetMenu(fileName = "HealItem",menuName = "Item/HealItem")]
public class HealItem : Item{
    public float healAmount;
    public override string smallDescription => TextResolver.GetTextWithParams("item."+id+".smalldescription",("heal",healAmount+""));
    public override void Use(){
        base.Use();
        Debug.Log(TextResolver.GetTextWithParams("item.heal.use",("amount",healAmount.ToString())));
        Debug.Log(smallDescription);
    }
}