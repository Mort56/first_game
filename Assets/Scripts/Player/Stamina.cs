using System;
using UnityEngine;

public class Stamina : MonoBehaviour
{
    [SerializeField] private float drainPerSecond;
    [SerializeField] private float fillDuration;
    [SerializeField] private PlayerStatsController playerStatsSO;

    private Stat _maxStamina;
    private float _currentStamina;
    private bool _canRun = true;

    public event EventHandler onFilledChange;
    public bool IsRun { get; private set; }

    private void Awake()
    {
        _maxStamina = playerStatsSO.Get(StatType.Stamina);
    }

    private void Start()
    {
        _currentStamina = _maxStamina.value;
        onFilledChange?.Invoke(this, EventArgs.Empty);
    }

    public float GetNormalized()
    {
        return _currentStamina / _maxStamina.value;
    }

    private void Update()
    {
        bool runPressed = PlayerInputController.Instance.IsRunPressed;

        if (runPressed && _canRun)
        {
            IsRun = true;
            ChangeStamina(-drainPerSecond * Time.deltaTime);

            if (_currentStamina <= 0f)
            {
                IsRun = false;
                _canRun = false;
            }
        }
        else
        {
            IsRun = false;

            if (_currentStamina < _maxStamina.value)
            {
                _canRun = false;
                ChangeStamina(_maxStamina.value / fillDuration * Time.deltaTime);
            }
            else
            {
                _canRun = true;
            }
        }
    }

    private void ChangeStamina(float delta)
    {
        _currentStamina = Mathf.Clamp(_currentStamina + delta, 0f, _maxStamina.value);
        onFilledChange?.Invoke(this, EventArgs.Empty);
    }
}