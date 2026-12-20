using System;
using System.Collections.Generic;
using UnityEngine;

// Put ONE of these in the scene (an empty GameObject is fine).
public class MenuRouter : MonoBehaviour{
    // "Main" in your main menu scene. Leave EMPTY in the game scene
    // so no menu is shown until something opens one.
    public string startScreen = "";
    public static MenuRouter instance;
    static readonly Dictionary<string, Action> handlers = new Dictionary<string, Action>();

    public Dictionary<string, MenuScreen> screens = new Dictionary<string, MenuScreen>();
    readonly Stack<MenuScreen> stack = new Stack<MenuScreen>();

    public static bool IsOpen => instance != null && instance.stack.Count > 0;

    // true when the first screen opens, false when the last one closes
    public static event Action<bool> OpenChanged;

    void Awake(){
        instance = this;
        stack.Clear();

        foreach (var s in FindObjectsByType<MenuScreen>(FindObjectsInactive.Include)){
            screens[s.screenName] = s;
            s.Hide();
        }
        if (!string.IsNullOrEmpty(startScreen)) Push(startScreen, null);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics(){
        instance = null;
        handlers.Clear();
        OpenChanged = null;
    }

    void OnDestroy(){
        handlers.Clear();
        OpenChanged = null;
        if (instance == this) instance = null;
    }

    // ---- Called by MenuItem and by input scripts ----
    public static void Do(string id){
        if (id == "back") instance.Pop();
        else if (id == "close") instance.CloseAll();
        else if (id.StartsWith("goto:")) instance.Push(id.Substring(5), null);
        else if (handlers.TryGetValue(id, out var handler)){
            Debug.Log("fired handler with id "+id);
            handler();
        } 
        else Debug.LogWarning($"Menu action "+id+" has no handler.");
    }
    // ---- Called by your own game code ----
    public static void On(string id, Action handler){
        //print("arrived in On() with id "+id);
        if(handlers.ContainsKey(id)) if(handlers[id]==handler) return;
        handlers[id] = handler;
    }

    // Use this when the screen needs data, e.g. which shop to load.
    public static void Open(string screenName, string arg = null){
        instance.Push(screenName, arg);

    }

    void Push(string screenName, string arg){
        if (!screens.TryGetValue(screenName, out var screen)){
            Debug.LogError($"No MenuScreen named '{screenName}'.");
            return;
        }
        if (stack.Count > 0 && stack.Peek() == screen){
            screen.Open(arg); // re-init with new arg; delete this line to fully ignore
            return;
        }

        bool wasClosed = stack.Count == 0;
        if (!wasClosed && !screen.overlay) stack.Peek().Hide();
        stack.Push(screen);
        screen.Open(arg);
        if (wasClosed) OpenChanged?.Invoke(true);
    }

    void Pop(){
        if (stack.Count == 0) return;

        // In the main menu scene the first screen can't be backed out of.
        bool isFirst = stack.Count == 1;
        if (isFirst && !string.IsNullOrEmpty(startScreen)) return;

        stack.Pop().Hide();
        if (stack.Count > 0){
            stack.Peek().Show();
            stack.Peek().ResetNav();
        } 
        else{
            OpenChanged?.Invoke(false);
            DialogBoxController.Resume();
        } 
    }

    void CloseAll(){
        if (stack.Count == 0) return;
        while (stack.Count > 0) stack.Pop().Hide();
        OpenChanged?.Invoke(false);
        DialogBoxController.Resume();
    }
}
public interface IMenuInit{
    void Init(string id);
}