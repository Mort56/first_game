using System;
using UnityEngine;

public class ExperienceManager : MonoBehaviour
{
    [SerializeField] private float experienceRequiredForUpgrade = 100f;
    [SerializeField] private float experienceByOrb;
    [SerializeField] private float modifier = 1.15f;
    [SerializeField] private float minExperienceByOrb = 8f;
    [SerializeField] private float maxExperienceByOrb = 12f;
    private float _currentExperience;

    public static ExperienceManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
        _currentExperience = 0f;
    }

    private void OnEnable()
    {
        ExperienceOrb.onTakeOrb += ExperienceOrb_onTakeOrb;
        ExperienceBar.onBarFilledUp += ExperienceBar_onBarFilledUp;
    }

    private void Start()
    {
        _currentExperience = 0;
    }

    private void ExperienceBar_onBarFilledUp(object sender, EventArgs e)
    {
        _currentExperience -= experienceRequiredForUpgrade;
        experienceRequiredForUpgrade *= modifier;
    }

    private void ExperienceOrb_onTakeOrb(object sender, EventArgs e)
    {
        experienceByOrb = GetRandomExpirienceByOrb();
        _currentExperience += experienceByOrb;
    }

    private float GetRandomExpirienceByOrb()
    {
        return UnityEngine.Random.Range(minExperienceByOrb, maxExperienceByOrb);
    }

    public float GetNormalized()
    {
        return _currentExperience / experienceRequiredForUpgrade;
    }

    private void OnDisable()
    {
        ExperienceOrb.onTakeOrb -= ExperienceOrb_onTakeOrb;
    }
}
