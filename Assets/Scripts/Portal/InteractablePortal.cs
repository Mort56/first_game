using UnityEngine;

public class InteractablePortal : AbstractInteractable
{
    [SerializeField] private GameObject gameManager;
    [SerializeField] private SceneChange sceneChange;

    private void Awake()
    {
        sceneChange = FindAnyObjectByType<SceneChange>();
    }

    protected override void StartAnimation()
    {
        animator.SetTrigger(IsActivatedHash);
    }

    public void StartGame()
    {
        DontDestroyOnLoad(gameManager);
        sceneChange.StartChangeScene(Scenes.game);
    }
}
