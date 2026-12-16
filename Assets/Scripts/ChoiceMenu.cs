using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChoiceMenu : MonoBehaviour{
    public ButtonNavigator navigator;
    public CustomButton prefab;
    public Transform container;                    //an empty child of the dialogue box, where the first button goes
    public Vector2 step = new Vector2(0, -1.2f);   //offset between buttons: (0,-1.2) = vertical stack, (2,0) = row

    private List<CustomButton> spawned = new List<CustomButton>();

    void Awake(){
        DialogBoxController.OnChoicesShown = Show;
        DialogBoxController.OnChoicesHidden = Hide;
    }

    void Show(List<string> labels){
        Clear(); //in case a previous set is still around
        int n = labels.Count;

        for(int i = 0; i < n; i++){
            CustomButton b = Instantiate(prefab, container);
            b.transform.localPosition = new Vector3(step.x * i, step.y * i, 0);
            b.GetComponentInChildren<TextMeshPro>().text = labels[i];
            int index = i; //copy, so each button remembers its own number
            b.onClick.AddListener(() => DialogBoxController.Choose(index));
            spawned.Add(b);
        }

        //navigation follows the layout direction, wrapping around
        bool horizontal = Mathf.Abs(step.x) > Mathf.Abs(step.y);
        for(int i = 0; i < n && n > 1; i++){
            CustomButton prev = spawned[(i - 1 + n) % n];
            CustomButton next = spawned[(i + 1) % n];
            if(horizontal){ spawned[i].left = prev; spawned[i].right = next; }
            else          { spawned[i].up = prev;   spawned[i].down = next; }
        }

        navigator.Activate(spawned[0]);
    }

    void Hide(){
        navigator.Deactivate();
        Clear();
    }

    private void Clear(){
        for(int i = 0; i < spawned.Count; i++){
            spawned[i].gameObject.SetActive(false); //vanishes now, Destroy happens at end of frame
            Destroy(spawned[i].gameObject);
        }
        spawned.Clear();
    }
}