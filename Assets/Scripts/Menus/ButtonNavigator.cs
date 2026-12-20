using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonNavigator : MonoBehaviour{
    public static ButtonNavigator instance;
    public CustomButton defaultButton;   //where the selection starts
    public bool activeOnStart = false;   //tick this for a normal menu that is always on

    private CustomButton selected;
    private bool active;
    private int activatedFrame = -1;

    private InputHandler handler;

    void Awake(){
        instance=this;
        handler = InputHandler.instance;
        handler.navigateAction = InputSystem.actions.FindAction("Navigate");
        handler.submitAction = InputSystem.actions.FindAction("Submit");
        if(activeOnStart) Activate();
        Deactivate();
    }

    //turns navigation on and selects a button (the given one, or the default)
    public void Activate(CustomButton start = null){
        handler.menuInputs=true;
        handler.SwitchInputs();
        Debug.Log("started with "+start.GetComponent<MenuItem>().name);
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
        handler.menuInputs=false;
        handler.SwitchInputs();
    }

    public void Select(CustomButton b){
        if(b == null) return;
        Debug.Log("Select " + b.name + "\n" + System.Environment.StackTrace);
        if(selected != null) selected.SetSelected(false);
        selected = b;
        selected.SetSelected(true);
    }

    void Update(){
        if(!active || selected == null || Keyboard.current == null) return;
        if(Time.frameCount == activatedFrame) return;
        if(handler.navigateAction.WasPressedThisFrame()){
            Vector2 input = handler.navigateAction.ReadValue<Vector2>();
            if(input.y>0) Move(0);
            if(input.y<0) Move(1);
            if(input.x<0) Move(2);
            if(input.x>0) Move(3);
        }
        if(handler.submitAction.WasPressedThisFrame()) selected.Click();
    }

    //dir: 0 up, 1 down, 2 left, 3 right. Skips buttons that are hidden
    private void Move(int dir){
        CustomButton next = selected;
        for(int i = 0; i < 10; i++){ //limit, so a loop of hidden buttons can't freeze the game
            next = Neighbor(next, dir);
            if(next == null) return;
            if(next.gameObject){ Select(next); return; }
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