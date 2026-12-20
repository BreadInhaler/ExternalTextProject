using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(MenuScreen))]
public class ShopHandler : MonoBehaviour , IMenuInit{
    private static string absPath=Application.streamingAssetsPath;
    private static string vendorPath=absPath + "/Vendors/";
    [SerializeField]
    private Inventory inventory = new Inventory();
    private InventoryData inventoryData;
    public GameObject itemButton;
    public byte maxButtons;
    [SerializeField]private int buyAmount=1; 
    [SerializeField]private Item selectedItem;
    [SerializeField]private bool buying;
    public Player player;
    void Awake(){
        gameObject.GetComponent<MenuScreen>().Opened += Init;
    }
    void OnDestroy(){
        gameObject.GetComponent<MenuScreen>().Opened -= Init;
    }
    public void Init(string id){
        inventoryData = LoadVendor(id);
        inventory=ConvertInventoryDataToInventory(inventoryData);
        MenuRouter.On("transaction_cancel",  () => CancelTransaction());
        MenuRouter.On("buy_list",  () => OpenList(inventory,true));
        MenuRouter.On("sell_list",  () => OpenList(player.inventory,false));
        InputHandler.instance.navigateAction.Enable();
        RefreshPlayerGold();
    }
    private void FillItemList(Inventory inventory){
        MenuScreen mainScreen=MenuRouter.instance.screens["shop"];
        MenuScreen itemListScreen=MenuRouter.instance.screens["item_list"];
        CustomButton previous = null;
        CustomButton[] mainButtons = mainScreen.GetComponentsInChildren<CustomButton>();
        CustomButton[] itemButtons = itemListScreen.GetComponentsInChildren<CustomButton>();
        //Debug.Log(mainButtons.Length+" amount of buttons in "+mainScreen.gameObject.name);

        for(int i=itemButtons.Length-1;i>=0;i--) DestroyImmediate(itemButtons[i].gameObject);

        for (byte i = 0; i < maxButtons && i < inventory.GetAllItems().Count; i++){
            GameObject obj = Instantiate(itemButton, itemListScreen.transform);
            CustomButton current = obj.GetComponent<CustomButton>(); 
            TextMeshPro[] texts = current.GetComponentsInChildren<TextMeshPro>();
            Item currentItem = inventory.GetItemInInventory(i);
            texts[0].text = currentItem.gameName;
            texts[1].text = currentItem.smallDescription;
            texts[2].text = currentItem.cost.ToString()+" G";
            string action= buying?"buy_":"sell_";
            current.GetComponent<MenuItem>().actionId=action+currentItem.id;
            MenuRouter.On(action+currentItem.id,()=>SelectItem(currentItem));
            current.GetComponent<MenuItem>().ForceSubscribe();
            print("subscribed "+action+currentItem.id);
            int button = buying?1:2;
            if(i==0){
                current.up=mainButtons[button];
                mainButtons[1].down=current;
                mainButtons[2].down=current;
            }
            if (previous != null){
                current.up = previous;
                previous.down = current;
            }
            previous = current;
        }
        itemButtons = itemListScreen.GetComponentsInChildren<CustomButton>();
        if(itemButtons.Length==0){
            CancelTransaction();
            mainScreen.ResetNav();
        }else itemListScreen.ResetNav();
    }
    void Update(){
        HandleTransaction();
    }
    //-----------------------------------Transaction Handling & Button Mapping ----------------------------------
    private void OpenList(Inventory inventory,bool isBuying=true){
        buying=isBuying;
        FillItemList(inventory);
        if(MenuRouter.instance.screens["item_list"].isOpen) MenuRouter.Do("back");
        MenuRouter.Open("item_list");   // pushes the sub menu on the stack
    }
    private void RefreshPlayerGold(){
        GetComponent<MenuScreen>().SetText("player_gold",player.wallet.GetAmount().ToString()+" G");
    }
    private void HandleTransaction(){
        if(selectedItem==null) return;
        Action action = buying?()=>BuyItem():()=>SellItem();
        MenuRouter.On("transaction_confirm", action);
        Vector2 input = InputHandler.instance.navigateAction.ReadValue<Vector2>();
        if(InputHandler.instance.navigateAction.WasPressedThisFrame()){
            if(buying){
                int finalAmount=selectedItem.cost*(buyAmount+1);
                if(input.y<0){//down
                    if(buyAmount<=1) buyAmount=player.wallet.GetAmount()/selectedItem.cost;
                    else buyAmount--;
                } 
                else if(input.y>0 && player.wallet.HasEnough(finalAmount)) buyAmount++;
            }else{
                if(input.y<0){//down
                    if(buyAmount>0) buyAmount=player.inventory.GetItemQuantity(selectedItem);
                    else buyAmount--;
                } 
                else if(input.y>0 && player.inventory.GetItemQuantity(selectedItem) >buyAmount) buyAmount++;
            }
            RefreshTransactionText();

        }
    }
    private void RefreshTransactionText(){
        int finalAmount = selectedItem.cost*buyAmount;
        string finalText = selectedItem.cost.ToString()+" G x "+buyAmount+" = "+finalAmount;
        MenuScreen ms=MenuRouter.instance.screens["transaction"];
        ms.SetText("transaction_text",finalText);
        ms.SetText("transaction_item",selectedItem.gameName);
        RefreshPlayerGold();
    }
    private void BuyItem(){
        int finalAmount = selectedItem.cost*buyAmount;
        Debug.Log("bought "+buyAmount+" "+selectedItem.gameName+"s");
        if(player.wallet.HasEnough(finalAmount)){
            player.inventory.AddItem(selectedItem,buyAmount);
            player.wallet.RemoveAmount(finalAmount);
        }else print("Not enough money");
        RefreshPlayerGold();
        CancelTransaction();
    }
    private void SellItem(){
        int finalAmount = selectedItem.cost*buyAmount;
        Debug.Log("bought "+buyAmount+" "+selectedItem.gameName+"s");
        player.inventory.RemoveItem(selectedItem,buyAmount);
        player.wallet.AddAmount(finalAmount);
        RefreshPlayerGold();
        CancelTransaction();
        FillItemList(player.inventory);
    }
    private void SelectItem(Item item){
        selectedItem=item;
        buyAmount=1;
        MenuRouter.Do("goto:transaction");
        RefreshTransactionText();
    }
    private void CancelTransaction(){
        selectedItem=null;
        buyAmount=1;
        MenuRouter.Do("back");
    }
    //-----------------------------------Inventory Loading ----------------------------------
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