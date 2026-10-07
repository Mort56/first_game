using System;
using System.Collections;
using UnityEngine;

public class Stamina : MonoBehaviour
{
    [SerializeField] private float maxStamina;
    [SerializeField] private float currentStamina;
    [SerializeField] private float changeValue;
    [SerializeField] private float filledUpDuration;
    private bool _isCanRun = true;
    private bool _isRun = false;
    public float MaxStamina => maxStamina;

    public event EventHandler onFilledChange;

    public float GetNormalized()
    {
        return currentStamina / maxStamina;
    }

    public void Increase(float value)
    {
        maxStamina += value;
        currentStamina = maxStamina;
        onFilledChange?.Invoke(this, EventArgs.Empty);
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
            progress = Mathf.Clamp01(currentStamina / maxStamina);
            currentStamina -= changeValue;
            onFilledChange?.Invoke(this, EventArgs.Empty);
            yield return null;
        }
        currentStamina = 0f;
        onFilledChange?.Invoke(this, EventArgs.Empty);
        StartCoroutine(FillStaminaCoroutine());
        yield return null;
    }

    public bool IsRun => _isRun;

    private IEnumerator FillStaminaCoroutine()
    {
        _isRun = false;
        var progress = Mathf.Clamp01(currentStamina / maxStamina);
        var elapsed = progress * filledUpDuration;
        while (progress < 0.99f)
        {
            progress = Mathf.Clamp01(elapsed / filledUpDuration);
            elapsed += Time.deltaTime;
            currentStamina = maxStamina * progress;
            onFilledChange?.Invoke(this, EventArgs.Empty);
            yield return null;
        }
        currentStamina = maxStamina;
        onFilledChange?.Invoke(this, EventArgs.Empty);
        _isCanRun = true;
        yield return null;
    }
}
