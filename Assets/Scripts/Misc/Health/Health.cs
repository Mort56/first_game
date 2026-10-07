using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private float shield;
    private float _currentHealth;
    private float _deathDuration = 0.15f;
    private WaitForSeconds _waitDeathDuration;

    public float Shield => shield;
    public float MaxHealth => maxHealth;

    public event EventHandler onHealthUp;
    public event EventHandler onHealthDown;
    public event EventHandler onDeath;

    private void Awake()
    {
        _waitDeathDuration = new WaitForSeconds(_deathDuration);
        _currentHealth = maxHealth;
    }
    
    public void TakeDamage(float damage)
    {
        if (shield <= damage)
            _currentHealth -= damage - shield;
        if (_currentHealth < 0)
            _currentHealth = 0;
        onHealthDown?.Invoke(this, EventArgs.Empty);
        if (_currentHealth <= 0)
        {
            onDeath?.Invoke(this, EventArgs.Empty);
            StartCoroutine(DieCoroutine());
        }
    }

    public void TakeHealth(float value)
    {
        _currentHealth += value;
        if (_currentHealth > maxHealth)
            _currentHealth = maxHealth;
        onHealthUp?.Invoke(this, EventArgs.Empty);
    }

    public float GetNormalizedHealth()
    {
        return _currentHealth / maxHealth;
    }

    private IEnumerator DieCoroutine()
    {
        yield return _waitDeathDuration;
        GameInfo.instance.ChangeNumberOfMurders();
        gameObject.SetActive(false);
    }

    public void Increase(TypeOfComponentsChangedByUpgradeCards component, float value)
    {
        switch (component)
        {
            case TypeOfComponentsChangedByUpgradeCards.Health:
                maxHealth += value;
                _currentHealth = maxHealth;
                onHealthUp?.Invoke(this, EventArgs.Empty);
                break;
            case TypeOfComponentsChangedByUpgradeCards.Shield:
                shield += value;
                break;
        }
    }
}