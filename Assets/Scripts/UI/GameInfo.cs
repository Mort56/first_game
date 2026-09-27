using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameInfo : MonoBehaviour
{
    [SerializeField] private Text time;
    [SerializeField] private Text fps;
    [SerializeField] private Text murders;
    [SerializeField] private float fpsCooldown = 0.2f;
    private float _numberOfMurders;
    public static GameInfo instance;
    private float _currentTime;
    private WaitForSeconds _showFpsCooldown;

    private void Awake()
    {
        instance = this;
        _showFpsCooldown = new WaitForSeconds(fpsCooldown);
        _currentTime = 0f;
        StartCoroutine(ChangeTimeInGameCoroutine());
        StartCoroutine(ShowFpsCoroutine());
    }

    private IEnumerator ChangeTimeInGameCoroutine()
    {
        while (true)
        {
            _currentTime += Time.deltaTime;

            int minutes = (int)(_currentTime / 60);
            int seconds = (int)_currentTime % 60;
            int milliseconds = (int)(_currentTime * 100) % 100;

            time.text = $"{minutes:00}:{seconds:00}:{milliseconds:00}";

            yield return null;
        }
    }

    private IEnumerator ShowFpsCoroutine()
    {
        while (true)
        {
            fps.text = $"FPS:\n {1f / Time.deltaTime:0}";
            yield return _showFpsCooldown;
        }
    }

    public void ChangeNumberOfMurders()
    {
        _numberOfMurders++;
        murders.text = "KILLS:\n " + _numberOfMurders;
    }
}