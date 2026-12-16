using System.IO;
using UnityEngine;
[CreateAssetMenu(fileName = "ShopOpenEvent",menuName = "DialogEvent/ShopOpen")]
public class ShopOpenEvent : DialogEvent{
    public override void Execute(){
        DialogBoxController.Pause();
        MenuRouter.Do("goto:shop");
        Debug.Log("opened the shop");
    }
}