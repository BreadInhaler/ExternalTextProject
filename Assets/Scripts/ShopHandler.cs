using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ShopHandler{
    private static string absPath=Application.streamingAssetsPath;
    private static string vendorPath=absPath + "Vendors/";
    public Inventory inventory = new Inventory();
    public InventoryData inventoryData;
    public void Init(string id){
        inventoryData = LoadVendor(id);
        inventory=ConvertInventoryDataToInventory(inventoryData);
    }
    public void FillShopItems(){

    }
    private Inventory ConvertInventoryDataToInventory(InventoryData data){
        Inventory inv = new Inventory();
        for(int i=0;i<data.inventorySlots.Count;i++){
            Item item = LookUpResources.GetItemById(data.inventorySlots[i].id);
            if(item!=null) inv.AddItem(item,data.inventorySlots[i].quantity);
            else return inv;
        }
        if(inv!=null) return inv;
        else return null;
    } 
    private InventoryData LoadVendor(string vendor){
        if(File.Exists(vendorPath+vendor+".json")){
           string json = File.ReadAllText(vendorPath+vendor+".json");
           InventoryData data = JsonUtility.FromJson<InventoryData>(json);
           Debug.Log("Vendor loaded from -> "+vendorPath+vendor+".json");
           return data;
        }else{
            Debug.LogWarning("Vendor file not found at: " + vendorPath+vendor+".json");
            return null;
        }
    }
}
[System.Serializable]
public class InventoryData{
    public List<InventorytSlotData> inventorySlots;
}
[System.Serializable]
public class InventorytSlotData{
    public string id;
    public int quantity;
}