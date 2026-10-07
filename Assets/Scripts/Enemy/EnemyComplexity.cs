using System;
using System.Collections;
using UnityEngine;

public class EnemyComplexity : MonoBehaviour
{
    [SerializeField] private Health enemyHealth;
    [SerializeField] private EnemyMovement enemyMovement;
    [SerializeField] private AbstractEnemyAttack abstractEnemyAttack;
    [SerializeField] private float timeToComplexityUp = 10f;
    [SerializeField] private float shieldModifier = 0.02f;
    [SerializeField] private float healthModifier = 0.01f;
    [SerializeField] private float speedModifier = 0.01f;
    [SerializeField] private float damagedModifier = 0.02f;
    private WaitForSeconds _timeToComplexityUp;

    private void Awake()
    {
        _timeToComplexityUp = new WaitForSeconds(timeToComplexityUp);
    }

    private void OnEnable()
    {
        StartCoroutine(ChangeEnemiesComplexityCoroutine());
    }

    private IEnumerator ChangeEnemiesComplexityCoroutine()
    {
        while (true)
        {
            enemyHealth.Increase(TypeOfComponentsChangedByUpgradeCards.Health, MathF.Round(enemyHealth.MaxHealth * healthModifier, 2));
            enemyHealth.Increase(TypeOfComponentsChangedByUpgradeCards.Shield, MathF.Round(enemyHealth.Shield * shieldModifier, 2));
            enemyMovement.Increase(MathF.Round(enemyMovement.Speed * speedModifier, 2));
            abstractEnemyAttack.Increase(MathF.Round(abstractEnemyAttack.Damage * damagedModifier, 2));
            yield return _timeToComplexityUp;
        }
    }
}