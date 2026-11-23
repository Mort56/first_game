using System.Collections;
using UnityEngine;

public class PlayerTakeExperience : AbstractFindByRadius
{
    [SerializeField] private PlayerStatsController playerStatsSO;
    [SerializeField] private float timeBetweenExperienceCollections = 0.25f;

    private Stat _magnitism;
    private WaitForSeconds _waitTimeBetweenExperienceCollections;

    protected override void Awake()
    {
        base.Awake();
        _waitTimeBetweenExperienceCollections = new WaitForSeconds(timeBetweenExperienceCollections);
        _magnitism = playerStatsSO.Get(StatType.Magnetism);
    }

    private void Start()
    {
        radius = _magnitism.value;
        StartCoroutine(ExperienceCollectionsCoroutine());
    }

    private void OnEnable()
    {
        _magnitism.onValueChanged += _magnitism_onValueChanged;
    }

    private void _magnitism_onValueChanged(float obj)
    {
        radius = obj;
    }

    private IEnumerator ExperienceCollectionsCoroutine()    
    {
        while (true)
        {
            EffectToTargetInRadius();
            for (var i = 0; i < numberOfTargetsFound; i++)
            {
                if (objects[i].TryGetComponent<ExperienceOrb>(out var orb))
                    orb.ChasingPlayer();
            }    
            yield return _waitTimeBetweenExperienceCollections;
        }
    }

    private void OnDisable()
    {
        _magnitism.onValueChanged -= _magnitism_onValueChanged;
    }
}
