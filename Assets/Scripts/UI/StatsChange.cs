using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class StatsChange : MonoBehaviour
{
    [SerializeField] private List<StatDisplayEntry> allStats;
    [SerializeField] private UpgradeCardVisual upgradeCardVisual;
    [SerializeField] private PlayerStatsController playerStatsSO;
    [SerializeField] private WeaponController weaponController;
    private Dictionary<StatType, float> stats = new Dictionary<StatType, float>();

    private void Awake()
    {
        stats.Add(StatType.Health, playerStatsSO.Get(StatType.Health).value);
        stats.Add(StatType.Luck, playerStatsSO.Get(StatType.Luck).value);
        stats.Add(StatType.Magnetism, playerStatsSO.Get(StatType.Magnetism).value);
        stats.Add(StatType.Stamina, playerStatsSO.Get(StatType.Stamina).value);
        stats.Add(StatType.Vampirism, playerStatsSO.Get(StatType.Vampirism).value);
        stats.Add(StatType.AttackCooldown, playerStatsSO.Get(StatType.AttackCooldown).value);
        stats.Add(StatType.Count, playerStatsSO.Get(StatType.Count).value);
        stats.Add(StatType.Damage, playerStatsSO.Get(StatType.Damage).value);
        stats.Add(StatType.Scale, playerStatsSO.Get(StatType.Scale).value);
        stats.Add(StatType.Shield, playerStatsSO.Get(StatType.Shield).value);
        stats.Add(StatType.Speed, playerStatsSO.Get(StatType.Speed).value);
        InitialStatSetup();
    }

    private void OnEnable()
    {
        upgradeCardVisual.OnClickCard += UpgradeCardVisual_OnClickCard;
        weaponController.onStatsChanged += WeaponController_onStatsChanged;
    }

    private void WeaponController_onStatsChanged(Weapon weapon)
    {
        stats[StatType.AttackCooldown] = playerStatsSO.Get(StatType.AttackCooldown).value;
        stats[StatType.Count] = playerStatsSO.Get(StatType.Count).value;
        stats[StatType.Damage] = playerStatsSO.Get(StatType.Damage).value;
        stats[StatType.Scale] = playerStatsSO.Get(StatType.Scale).value;
        InitialStatSetup();
    }

    private void UpgradeCardVisual_OnClickCard(object sender, UpgradeCardEventArgs eventArgs)
    {
        ChangeStatsValue(eventArgs.Component, eventArgs.Value);
    }

    private void OnDisable()
    {
        upgradeCardVisual.OnClickCard -= UpgradeCardVisual_OnClickCard;
    }

    private void ChangeStatsValue(StatType component, float value)
    {
        int index = allStats.FindIndex(s => s.CardType == component);
        var entry = allStats[index];
        entry.Value += value;
        entry.TextDisplay.text = "" + entry.Value;
        allStats[index] = entry;
    }

    private void InitialStatSetup()
    {
        for (var i = 0; i < allStats.Count; i++)
        {
            var entry = allStats[i];

            entry.Value = stats[entry.CardType];

            entry.TextDisplay.text = "" + entry.Value;
            allStats[i] = entry;
        }
    }
}

[System.Serializable]
public struct StatDisplayEntry
{
    public StatType CardType;
    public Text TextDisplay;
    public float Value;
    public Image Icon;
}