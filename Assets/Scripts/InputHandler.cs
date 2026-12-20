using UnityEngine;
using UnityEngine.InputSystem;
public class InputHandler : MonoBehaviour{
    public InputAction submitAction;
    public InputAction navigateAction;
    public InputAction interactAction;
    public static InputHandler instance;
    public bool menuInputs;
    public void Awake(){
        instance=this;
        submitAction=InputSystem.actions.FindAction("Submit");
        navigateAction=InputSystem.actions.FindAction("Navigate");
        interactAction=InputSystem.actions.FindAction("Interact");
        submitAction.Enable();
        navigateAction.Enable();
        interactAction.Enable();
    }
    public void SwitchInputs(){
        if(menuInputs){
            submitAction.Enable();
            navigateAction.Enable();
            interactAction.Disable();
        }else{
            submitAction.Disable();
            navigateAction.Disable();
            interactAction.Enable();
        }
    }
}