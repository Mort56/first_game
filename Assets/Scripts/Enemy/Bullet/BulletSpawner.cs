using UnityEngine;

public class BulletSpawner : GenericItemPoolManager<BulletMovement>
{
    public static BulletSpawner Instance { get; private set; }

    protected override void Awake()
    {
        Instance = this;
        base.Awake();
    }
}
