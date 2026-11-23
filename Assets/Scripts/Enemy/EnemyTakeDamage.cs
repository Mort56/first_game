using UnityEngine;

public class EnemyTakeDamage : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerStatsController playersStatsSO;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.weapon))
        {
            health.TakeDamage(playersStatsSO.Get(StatType.Damage).value);
            playerHealth.TakeHealth(playersStatsSO.Get(StatType.Vampirism).value);
        }
    }
}