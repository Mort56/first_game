using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChange : MonoBehaviour
{
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private Image playerImage;

    private Sequence _sequence;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
    }

    private async void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        _sequence?.Kill();
        await WaitAnySeconds();

        Time.timeScale = 1f;
        _sequence = DOTween.Sequence();
        _sequence.Append(background.DOFade(0f, 0.5f));
        _sequence.Join(playerImage.DOFade(0f, 0.5f));
    }

    public void StartChangeScene(string sceneName)
    {
        _sequence?.Kill();
        _sequence = DOTween.Sequence();

        Time.timeScale = 0f;

        _sequence.SetUpdate(true);
        _sequence.Append(background.DOFade(1f, 0.5f));
        _sequence.Join(playerImage.DOFade(1f, 0.5f));

        _sequence.OnComplete(() => SceneManager.LoadSceneAsync(sceneName));
    }

    private async UniTask WaitAnySeconds()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(3), DelayType.UnscaledDeltaTime, cancellationToken: this.GetCancellationTokenOnDestroy());
        StopAllCoroutines();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
    }
}