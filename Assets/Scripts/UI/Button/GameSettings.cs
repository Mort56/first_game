using UnityEngine;
using DG.Tweening;

public class GameSettings : MonoBehaviour
{
    [SerializeField] private GameObject buttonZone;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private SceneChange sceneChange;
    [SerializeField] private Canvas playerCanvas;

    private void Awake()
    {
        sceneChange = FindAnyObjectByType<SceneChange>();
    }

    public void OnClickSettings()
    {
        Time.timeScale = 0f;
        canvasGroup.GetComponent<RectTransform>()
        .DOAnchorPos(new Vector2(0, 0f), 1f)
        .SetUpdate(true)
        .OnComplete(() => Time.timeScale = 0f);
    }

    public void OnClickReturnToPlay()
    {
        canvasGroup.GetComponent<RectTransform>()
        .DOAnchorPos(new Vector2(0f, -1500f), 1f)
        .SetUpdate(true)
        .OnComplete(() => Time.timeScale = 1f);
    }

    public void OnClickReturnToMainMenu()
    {
        canvasGroup.GetComponent<RectTransform>()
        .DOAnchorPos(new Vector2(0f, -1500f), 1f)
        .SetUpdate(true).
        OnComplete(() =>
        {
            sceneChange.StartChangeScene(Scenes.startGame);
            playerCanvas.gameObject.SetActive(false);
        });   
    }

    public void OnClickQuit()
    {
        Application.Quit();
    }
}
