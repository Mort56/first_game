using UnityEngine;

public class BulletMovement : AbstractProjectileMovement
{
    private static readonly int DestroyBulletHash = Animator.StringToHash("destroyBullet");
    [SerializeField] private Animator animator;
    [SerializeField] private Health playerHealth;

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.CompareTag(Tags.player))
        {
            _direction = Vector2.zero;
            playerHealth.TakeDamage(_damage);
            _isNeedDestroy = true;
        }
        if (_isNeedDestroy)
            animator.SetTrigger(DestroyBulletHash);
    }

    public void ReturnBulletToPool()
    {
        BulletSpawner.Instance.ReturnItem(this);
    }
}
