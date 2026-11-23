using UnityEngine;

public abstract class AbstractFindByRadius : MonoBehaviour
{
    [SerializeField] protected float radius;
    [SerializeField] protected float hpChangeValue;
    [SerializeField] protected LayerMask targetLayer;
    [SerializeField] protected int targetsNumber;
    public int numberOfTargetsFound { get; private set; }
    protected Collider2D[] objects;

    private ContactFilter2D contactFilter;

    protected virtual void Awake()
    {
        objects = new Collider2D[targetsNumber];
        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(targetLayer);
        contactFilter.useLayerMask = true;
        contactFilter.useTriggers = true;
    }

    protected virtual void EffectToTargetInRadius()
    {
        numberOfTargetsFound = Physics2D.OverlapCircle(transform.position, radius, contactFilter, objects);
    }
}
