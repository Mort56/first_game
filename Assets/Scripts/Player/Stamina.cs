using System;
using System.Collections;
using UnityEngine;

public class Stamina : MonoBehaviour
{
    [SerializeField] private float changeValue;
    [SerializeField] private float filledUpDuration;
    [SerializeField] private PlayerStatsController playerStatsSO;
    
    private Stat _maxStamina;
    private float _currentStamina;
    
    private bool _isCanRun = true;
    private bool _isRun = false;

    public event EventHandler onFilledChange;

    private void Awake()
    {
        _maxStamina = playerStatsSO.Get(StatType.Stamina);
    }

    private void Start()
    {
        _currentStamina = _maxStamina.value;
        onFilledChange?.Invoke(this, new EventArgs());
    }

    public float GetNormalized()
    {
        return _currentStamina / _maxStamina.value;
    }

    private void Update()
    {
        if (_isCanRun && Input.GetKeyDown(KeyCode.LeftShift) && Time.timeScale > 0f)
            StartCoroutine(RunCoroutine());
        if (Input.GetKeyUp(KeyCode.LeftShift) && _isRun)
        {
            StopAllCoroutines();
            _isCanRun = false;
            StartCoroutine(FillStaminaCoroutine());
        }
    }

    private IEnumerator RunCoroutine()
    {
        _isRun = true;
        _isCanRun = false;
        var progress = 1f;
        while (progress > 0.01f)
        {
            progress = Mathf.Clamp01(_currentStamina / _maxStamina.value);
            _currentStamina -= changeValue;
            onFilledChange?.Invoke(this, EventArgs.Empty);
            yield return null;
        }
        _currentStamina = 0f;
        onFilledChange?.Invoke(this, EventArgs.Empty);
        StartCoroutine(FillStaminaCoroutine());
    }

    public bool IsRun => _isRun;

    private IEnumerator FillStaminaCoroutine()
    {
        _isRun = false;
        var progress = Mathf.Clamp01(_currentStamina / _maxStamina.value);
        var elapsed = progress * filledUpDuration;
        while (progress < 0.99f)
        {
            progress = Mathf.Clamp01(elapsed / filledUpDuration);
            elapsed += Time.deltaTime;
            _currentStamina = _maxStamina.value * progress;
            onFilledChange?.Invoke(this, EventArgs.Empty);
            yield return null;
        }
        _currentStamina = _maxStamina.value;
        onFilledChange?.Invoke(this, EventArgs.Empty);
        _isCanRun = true;
        yield return null;
    }
}
