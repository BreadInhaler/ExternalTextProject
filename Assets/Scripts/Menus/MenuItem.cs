using UnityEngine;

// Put this on any button object. Type an ID in the inspector.
// Replace CustomButton with the real class name of your button script.
[RequireComponent(typeof(CustomButton))]
public class MenuItem : MonoBehaviour{
    public string actionId;   // "play", "goto:Settings", "back", ...

    void Awake(){
        // Subscribe to the button's UnityEvent from code,
        // so nothing has to be dragged into the inspector.
        if(!string.IsNullOrEmpty(actionId)) GetComponent<CustomButton>().onClick.AddListener(() => MenuRouter.Do(actionId));
    }
    public void ForceSubscribe(){
        if(!string.IsNullOrEmpty(actionId)) GetComponent<CustomButton>().onClick.AddListener(() => MenuRouter.Do(actionId));
    }
}
