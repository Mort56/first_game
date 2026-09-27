using System.Collections;
using UnityEngine;

public class SwordAnimation : MonoBehaviour
{
    private static readonly int IsAttackHash = Animator.StringToHash("isAttack");
    [SerializeField] private Animator animator;
    [SerializeField] private float attackCooldown;
    private bool _isAttack = false;
    private WaitForSeconds _attackCooldown;

    private void Awake()
    {
        _attackCooldown = new WaitForSeconds(attackCooldown);
    }

    private void OnEnable()
    {
        StartCoroutine(SwordAttackCoroutine());
    }

    private IEnumerator SwordAttackCoroutine()
    {
        while (true)
        {
            _isAttack = !_isAttack;
            yield return _attackCooldown;
            animator.SetBool(IsAttackHash, _isAttack);
        }
    }
}