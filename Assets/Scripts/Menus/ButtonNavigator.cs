using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonNavigator : MonoBehaviour{
    public CustomButton defaultButton;   //where the selection starts
    public bool activeOnStart = false;   //tick this for a normal menu that is always on

    private CustomButton selected;
    private bool active;
    private int activatedFrame = -1;

    void Start(){
        if(activeOnStart) Activate();
    }

    //turns navigation on and selects a button (the given one, or the default)
    public void Activate(CustomButton start = null){
        CustomButton first = start != null ? start : defaultButton;
        if(first == null){ Debug.LogWarning("ButtonNavigator: no button to start on"); return; }
        active = true;
        activatedFrame = Time.frameCount; //ignore input this frame (see notes)
        Select(first);
    }

    //turns navigation off and clears the highlight
    public void Deactivate(){
        active = false;
        if(selected != null) selected.SetSelected(false);
        selected = null;
    }

    public void Select(CustomButton b){
        if(b == null) return;
        if(selected != null) selected.SetSelected(false);
        selected = b;
        selected.SetSelected(true);
    }

    void Update(){
        if(!active || selected == null || Keyboard.current == null) return;
        if(Time.frameCount == activatedFrame) return;

        Keyboard k = Keyboard.current;
        if(k.upArrowKey.wasPressedThisFrame    || k.wKey.wasPressedThisFrame) Move(0);
        if(k.downArrowKey.wasPressedThisFrame  || k.sKey.wasPressedThisFrame) Move(1);
        if(k.leftArrowKey.wasPressedThisFrame  || k.aKey.wasPressedThisFrame) Move(2);
        if(k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame) Move(3);
        if(k.enterKey.wasPressedThisFrame      || k.spaceKey.wasPressedThisFrame) selected.Click();
    }

    //dir: 0 up, 1 down, 2 left, 3 right. Skips buttons that are hidden
    private void Move(int dir){
        CustomButton next = selected;
        for(int i = 0; i < 10; i++){ //limit, so a loop of hidden buttons can't freeze the game
            next = Neighbor(next, dir);
            if(next == null) return;
            if(next.gameObject.activeInHierarchy){ Select(next); return; }
        }
    }

    private CustomButton Neighbor(CustomButton b, int dir){
        switch(dir){
            case 0: return b.up;
            case 1: return b.down;
            case 2: return b.left;
            default: return b.right;
        }
    }
}