using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private float attackCount = 1;
    [SerializeField] private float attackCooldown = 2f;
    private float _angle;
    public float AttackCount => attackCount;
    public float AttackCooldown => attackCooldown;

    public void ChangeTransform(Vector2 playerLastDirection)
    {
        _angle = Mathf.Atan2(playerLastDirection.y, playerLastDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, _angle);
    }

    public void Increase(TypeOfComponentsChangedByUpgradeCards component, float value)
    {
        switch (component)
        {
            case TypeOfComponentsChangedByUpgradeCards.AttackCooldown:
                attackCooldown = value; 
                break;
            case TypeOfComponentsChangedByUpgradeCards.Count:
                attackCount = value; 
                break;
        }
    }
}
