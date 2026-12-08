using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameInfo : MonoBehaviour
{
    [SerializeField] private Text time;
    [SerializeField] private Text fps;
    [SerializeField] private Text murders;
    [SerializeField] private float fpsCooldown = 0.2f;

    public int Minutes => _minutes;
    public int Seconds => _seconds;
    public int Milliseconds => _milliseconds;
    public int Murders => _numberOfMurders;

    private int _minutes;
    private int _seconds;
    private int _milliseconds;

    private int _numberOfMurders;
    private float _currentTime;
    private WaitForSeconds _showFpsCooldown;

    public static GameInfo instance { get; private set; }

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

            _minutes = (int)(_currentTime / 60);
            _seconds = (int)_currentTime % 60;
            _milliseconds = (int)(_currentTime * 100) % 100;

            time.text = $"{_minutes:00}:{_seconds:00}:{_milliseconds:00}";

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