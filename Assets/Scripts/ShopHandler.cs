using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(MenuScreen))]
public class ShopHandler : MonoBehaviour , IMenuInit{
    private static string absPath=Application.streamingAssetsPath;
    private static string vendorPath=absPath + "/Vendors/";
    [SerializeField]
    private Inventory inventory = new Inventory();
    private InventoryData inventoryData;
    public GameObject itemButton;
    public byte maxButtons;
    private byte buyAmount=0; 
    void Awake(){
        gameObject.GetComponent<MenuScreen>().Opened += Init;
        MenuRouter.On("buy_list",  () => OpenList(inventory));
        //MenuRouter.On("sell_list", () => OpenList(playerInventory));
    }
    void OnDestroy(){
        gameObject.GetComponent<MenuScreen>().Opened -= Init;
    }
    public void Init(string id){
        inventoryData = LoadVendor(id);
        inventory=ConvertInventoryDataToInventory(inventoryData);
    }
    private void OpenList(Inventory inventory){
        FillItemList(inventory);
        MenuRouter.Open("item_list");   // pushes the sub menu on the stack
    }
    private void FillItemList(Inventory inventory){
        MenuScreen ms=MenuRouter.instance.screens["item_list"];
        CustomButton previous = null;
        CustomButton[] buttons = ms.GetComponentsInChildren<CustomButton>();

        for(int i=buttons.Length-1;i>=0;i--) DestroyImmediate(buttons[i].gameObject);

        for (byte i = 0; i < maxButtons && i < inventory.GetAllItems().Count; i++){
            GameObject obj = Instantiate(itemButton, ms.transform);
            CustomButton current = obj.GetComponent<CustomButton>(); 
            TextMeshPro[] texts = current.GetComponentsInChildren<TextMeshPro>();
            Item currentItem = inventory.GetItemInInventory(i);
            texts[0].text = currentItem.gameName;
            texts[1].text = currentItem.smallDescription;
            texts[2].text = currentItem.cost.ToString()+" G";
            if(i==0){
                current.up=gameObject.GetComponentsInChildren<CustomButton>()[1];
                GetComponentsInChildren<CustomButton>()[1].down=current;
            }
            if (previous != null){
                current.up = previous;
                previous.down = current;
            }
            previous = current;
        }
        ms.ResetNav();
    }
    public void BuyItem(Item item, byte quantity){
        Debug.Log("bought "+quantity+" "+item.gameName+"'s");
    }
    private Inventory ConvertInventoryDataToInventory(InventoryData data){
        Inventory inv = new Inventory();
        for(int i=0;i<data.inventorySlots.Count;i++){
            Item item = LookUpResources.GetItemById(data.inventorySlots[i].id);
            if(item!=null) inv.AddItem(item,data.inventorySlots[i].quantity);
        }
        if(inv!=null) return inv;
        else return null;
    } 
    private InventoryData LoadVendor(string vendor){
        if(File.Exists(vendorPath+vendor+".json")){
           string json = File.ReadAllText(vendorPath+vendor+".json");
           InventoryData data = JsonUtility.FromJson<InventoryData>(json);
           //Debug.Log("Vendor loaded from -> "+vendorPath+vendor+".json");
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