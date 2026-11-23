using UnityEngine;

public class MainMenuButton : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject dontDestroyOnLoadObject;
    [SerializeField] private SceneChange sceneChange;

    public void onClickStart()
    {
        DontDestroyOnLoad(dontDestroyOnLoadObject);
        sceneChange.StartChangeScene(Scenes.startGame);
        gameObject.SetActive(false);
    }

    public void onClickQuit()
    {
        Application.Quit();       
    }
}
