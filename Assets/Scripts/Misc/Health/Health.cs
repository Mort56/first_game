using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour, IPoolable
{
    private float _maxHealth;
    private float _shield;
    private float _currentHealth;
    private bool _isDie = false;
    
    private float _deathDuration = 0.15f;
    private WaitForSeconds _waitDeathDuration;

    public float Shield => _shield;
    public float MaxHealth => _maxHealth;


    public event EventHandler onHealthUp;
    public event EventHandler onHealthDown;
    public event EventHandler onDeath;

    private void Awake()
    {
        _waitDeathDuration = new WaitForSeconds(_deathDuration);
    }
    
    public void TakeDamage(float damage)
    {
        if (!_isDie)
        {
            if (_shield <= damage)
                _currentHealth -= damage - _shield;
            if (_currentHealth < 0)
                _currentHealth = 0;
            onHealthDown?.Invoke(this, EventArgs.Empty);
            if (_currentHealth <= 0)
            {
                _isDie = true;
                onDeath?.Invoke(this, EventArgs.Empty);
                StartCoroutine(DieCoroutine());
            }
        }
    }

    public void TakeHealth(float value)
    {
        _currentHealth += value;
        if (_currentHealth > _maxHealth)
            _currentHealth = _maxHealth;
        onHealthUp?.Invoke(this, EventArgs.Empty);
    }

    public float GetNormalizedHealth()
    {
        return _currentHealth / _maxHealth;
    }

    private IEnumerator DieCoroutine()
    {
        yield return _waitDeathDuration;
        GameInfo.instance.ChangeNumberOfMurders();
        gameObject.SetActive(false);
    }

    public void Increase(StatType component, float value)
    {
        switch (component)
        {
            case StatType.Health:
                _maxHealth += value;
                _currentHealth = _maxHealth;
                onHealthUp?.Invoke(this, EventArgs.Empty);
                break;
            case StatType.Shield:
                _shield += value;
                break;
        }
    }

    public void ChangeMaxValue(float health, float shield)
    {
        _maxHealth = health;
        _currentHealth = _maxHealth;
        _shield = shield;
        onHealthUp?.Invoke(this, EventArgs.Empty);
    }

    public void OnSpawn()
    {
        _currentHealth = _maxHealth;
        _isDie = false;
    }
}