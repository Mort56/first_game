public class ExperienceOrbSpawner : GenericItemPoolManager<ExperienceOrb>
{
    public static ExperienceOrbSpawner Instance { get; private set; }

    protected override void Awake()
    {
        Instance = this;
        base.Awake();
    }
}
