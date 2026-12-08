using UnityEngine;

public class CloseRangeEnemyAttack : AbstractEnemyAttack
{
    [SerializeField] private float attackColliderFlipOffsetX = 0.25f;
    [SerializeField] private Collider2D enemyAttackCollider;
    private Vector2 _defaultPolygonOffset;

    private void OnEnable()
    {
        SetEnemyAttackCollider();
        DisableAttackCollider();
    }

    public void EnableAttackCollider()
    {
        enemyAttackCollider.enabled = true;
    }

    public void DisableAttackCollider()
    {
        enemyAttackCollider.enabled = false;
        ResetEnemyAttackCollider();
    }

    public void MoveEnemyAttackColliderToRight()
    {
        enemyAttackCollider.offset += Vector2.right * attackColliderFlipOffsetX;
    }

    private void ResetEnemyAttackCollider()
    {
        enemyAttackCollider.offset = _defaultPolygonOffset;
    }

    private void SetEnemyAttackCollider()
    {
        _defaultPolygonOffset = enemyAttackCollider.offset;
    }

    private void OnDisable()
    {
        DisableAttackCollider();
    }
}
