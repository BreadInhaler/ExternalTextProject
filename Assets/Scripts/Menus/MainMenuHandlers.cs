using UnityEngine;
using UnityEngine.SceneManagement;

// The only per-menu code you write. Put it anywhere in the scene.
public class MainMenuHandlers : MonoBehaviour{
    void Start(){
        MenuRouter.On("play", () => SceneManager.LoadScene("Game"));
        MenuRouter.On("quit", Application.Quit);
    }
}
