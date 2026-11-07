public class SpearSpawner : GenericItemPoolManager<SpearMovement>
{
    public static SpearSpawner Instance;

    protected override void Awake()
    {
        Instance = this;
        base.Awake();
    }
}