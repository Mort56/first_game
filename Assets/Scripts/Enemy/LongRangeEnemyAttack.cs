public class LongRangeEnemyAttack : AbstractEnemyAttack
{
    private BulletMovement _currentBullet;
    public void Shoot()
    {
        _currentBullet = BulletSpawner.Instance.GetItem();
        if (_currentBullet == null)
            return;
        _currentBullet.transform.position = transform.position;
        _currentBullet.GetTargetVector(PlayerTarget.playerTransform.position, damage);
    }
}