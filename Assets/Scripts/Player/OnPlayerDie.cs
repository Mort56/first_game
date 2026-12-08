using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class OnPlayerDie : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Canvas endCanvas;
    [SerializeField] private CanvasGroup mainGroup;
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private Text kills;
    [SerializeField] private Text time;
    [SerializeField] private SceneChange sceneChange;
    private Sequence sequence;

    private void Awake()
    {
        sceneChange = FindAnyObjectByType<SceneChange>();
        sequence = DOTween.Sequence();
    }

    private void OnEnable()
    {
        health.onDeath += Health_onDeath;
    }

    private void Health_onDeath(object sender, System.EventArgs e)
    {
        Time.timeScale = 0f;

        SetFinalResult();

        sequence?.Kill();
        sequence = DOTween.Sequence();
        sequence.SetUpdate(true);

        mainCanvas.gameObject.SetActive(false);
        endCanvas.gameObject.SetActive(true);

        sequence.Append(background.DOFade(1f, 0.5f))
            .OnComplete(() => ShowFinalResult());
    }

    private void SetFinalResult()
    {
        time.text = "TIME:" + "\n" + $"{GameInfo.instance.Minutes:00}:{GameInfo.instance.Seconds:00}:{GameInfo.instance.Milliseconds:00}";
        kills.text = "KILLS:" + "\n" + GameInfo.instance.Murders;
    }

    private void ShowFinalResult()
    {
        sequence?.Kill();
        sequence = DOTween.Sequence();
        sequence.SetUpdate(true);

        sequence.Append(mainGroup.transform.DOScale(1f, 0.5f));
        
        sequence.Append(time.DOFade(1f, 0.5f));
        sequence.Join(time.transform.DOPunchPosition(new Vector2(30f, 5f), 0.5f));
        
        sequence.Append(kills.DOFade(1f, 0.5f));
        sequence.Join(kills.transform.DOPunchPosition(new Vector2(30f, 5f), 0.5f));

        sequence.AppendInterval(1.5f);

        sequence.OnComplete(() => WaitForInput().Forget());
    }

    private async UniTaskVoid WaitForInput()
    {
        sequence?.Kill();
        
        await UniTask.WaitUntil(() => PlayerInputController.Instance.IsAnyButtonPressed);

        sequence = DOTween.Sequence();
        sequence.SetUpdate(true);
        sequence.Append(mainGroup.transform.DOScale(1.2f, 0.3f));
        sequence.Append(mainGroup.transform.DOScale(0f, 0.5f));
        sequence.OnComplete(() => sceneChange.StartChangeScene(Scenes.startGame));
    }
    
    private void OnDisable()
    {
        health.onDeath -= Health_onDeath;
    }
}
