using UnityEngine;

public abstract class AbstractEnemyAttack : MonoBehaviour
{
    [SerializeField] protected EnemyController enemyController;
    [SerializeField] protected Health playerHealth;
    protected float damage;
    protected float contactDamage;

    public float Damage => damage;

    protected virtual void Start()
    {
        if (enemyController != null)
        {
            damage = enemyController.Data.Damage;
            contactDamage = damage / 2f;
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.player))
            playerHealth.TakeDamage(damage);
    }

    protected void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Tags.player))
            playerHealth.TakeDamage(contactDamage);
    }

    public void Increase(float value)
    {
        damage += value;
        contactDamage = damage / 2f;
    }
}
