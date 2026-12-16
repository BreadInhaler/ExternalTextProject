using System;
using TMPro;
using UnityEngine;

// Goes on the item row prefab (NOT MenuItem: these buttons are made at runtime,
// and each one needs to say WHICH item it is, not just a fixed ID).
// Replace CustomButton with your button class.
public class ShopItemRow : MonoBehaviour{
    public CustomButton button;
    public TextMeshPro nameText;
    public TextMeshPro quantityText;
    public SpriteRenderer icon;

    public void Setup(Item item, int quantity, Action<Item, int> onPicked){
        nameText.text = item.gameName;
        quantityText.text = "x" + quantity;
        icon.sprite = item.icon;

        button.onClick.AddListener(() => onPicked(item, quantity));
    }
}