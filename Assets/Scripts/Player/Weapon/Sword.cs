using UnityEngine;

public class Sword : MonoBehaviour, IAttacker
{
    private static readonly int IsAttackHash = Animator.StringToHash("isAttack");
    [SerializeField] private Player player;
    [SerializeField] private Animator animator;
    private float _angle;

    public void ChangeDirection(Vector2 playerLastDirection)
    {
        _angle = Mathf.Atan2(playerLastDirection.y, playerLastDirection.x) * Mathf.Rad2Deg;
        transform.localRotation = Quaternion.Euler(0, 0, _angle);
    }

    public void Attack()
    {
        animator.SetTrigger(IsAttackHash);
    }

    private void Update()
    {
        ChangeDirection(player.LastDirection);
    }
}   
