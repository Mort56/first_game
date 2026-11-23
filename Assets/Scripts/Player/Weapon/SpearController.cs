using System.Collections;
using UnityEngine;

public class SpearController : AbstractFindByRadius, IAttacker
{
    [SerializeField] private float timeToFindTargetsObjects;
    private System.Random random;
    private Collider2D _currentTargetObject;
    private WaitForSeconds _frequency;
    private SpearMovement _currentSpear;

    protected override void Awake()
    {
        _frequency = new WaitForSeconds(timeToFindTargetsObjects);
        base.Awake();
        random = new System.Random();
    }

    private void Start()
    {
        StartCoroutine(FindTargetsByRadiusCoroutine());
    }

    public void Attack()
    {
        _currentTargetObject = numberOfTargetsFound > 0 ? objects[random.Next(numberOfTargetsFound)] : null;
        if (_currentTargetObject != null )
        {
            _currentSpear = SpearSpawner.Instance.GetItem();
            _currentSpear.transform.position = PlayerTarget.playerTransform.position;
            _currentSpear.GetTargetVector(_currentTargetObject.transform.position);
            _currentSpear.SetScale(transform);
            _currentSpear.TurnsStart();
        }
    }

    private IEnumerator FindTargetsByRadiusCoroutine()
    {
        while (true)
        {
            EffectToTargetInRadius();
            yield return _frequency;
        }
    }
}