using UnityEngine.SceneManagement;
using UnityEngine;

public class InteractablePortal : AbstractInteractable
{
    private static readonly string GameScene = "Game";
    [SerializeField] private GameObject gameManager;

    protected override void StartAnimation()
    {
        animator.SetTrigger(IsActivatedHash);
    }

    public void StartGame()
    {
        DontDestroyOnLoad(gameManager);
        SceneManager.LoadScene(GameScene);
    }
}
