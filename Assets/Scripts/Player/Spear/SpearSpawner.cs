public class SpearSpawner : GenericItemPoolManager<SpearMovement>
{
    public static SpearSpawner Instance { get; private set; }

    protected override void Awake()
    {
        Instance = this;
        base.Awake();
    }
}