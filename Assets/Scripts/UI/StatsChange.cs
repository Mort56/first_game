using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class StatsChange : MonoBehaviour
{
    [SerializeField] private List<StatDisplayEntry> allStats;
    [SerializeField] private UpgradeCardVisual upgradeCardVisual;

    private void OnEnable()
    {
        upgradeCardVisual.OnClickCard += UpgradeCardVisual_OnClickCard;
    }

    private void Start()
    {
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

    private void ChangeStatsValue(TypeOfComponentsChangedByUpgradeCards component, float value)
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

            switch (entry.CardType)
            {
                case TypeOfComponentsChangedByUpgradeCards.Health:
                    entry.Value = Player.Instance.PlayerHealth.MaxHealth;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.Stamina:
                    entry.Value = Player.Instance.PlayerStamina.MaxStamina;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.Speed:
                    entry.Value = Player.Instance.Speed;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.Shield:
                    entry.Value = Player.Instance.PlayerHealth.Shield;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.Vampirism:
                    entry.Value = Player.Instance.Vampirism;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.Luck:
                    entry.Value = Player.Instance.Luck;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.AttackCooldown:
                    entry.Value = Player.Instance.ActiveWeapon.AttackCooldown;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.Count:
                    entry.Value = Player.Instance.ActiveWeapon.AttackCount;
                    break;

                case TypeOfComponentsChangedByUpgradeCards.Damage:
                    entry.Value = Player.Instance.Damage;
                    break;

                default:
                    entry.Value = 0;
                    break;
            }

            entry.TextDisplay.text = "" + entry.Value;
            allStats[i] = entry;
        }
    }
}

[System.Serializable]
public struct StatDisplayEntry
{
    public TypeOfComponentsChangedByUpgradeCards CardType;
    public Text TextDisplay;
    public float Value;
    public Image Icon;
}