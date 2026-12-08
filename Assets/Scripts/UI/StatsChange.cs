using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatsChange : MonoBehaviour
{
    [SerializeField] private List<StatDisplayEntry> allStats;
    [SerializeField] private PlayerStatsController playerStatsSO;


    private void OnEnable()
    {
        foreach (var entry in allStats)
        {
            playerStatsSO.Get(entry.CardType).onValueChanged += OnStatChanged;
        }

        RefreshAll();
    }

    private void OnDisable()
    {
        foreach (var entry in allStats)
        {
            playerStatsSO.Get(entry.CardType).onValueChanged -= OnStatChanged;
        }
    }

    private void OnStatChanged(float _)
    {
        RefreshAll();
    }

    private void RefreshAll()
    {
        foreach (var entry in allStats)
        {
            entry.TextDisplay.text = playerStatsSO.Get(entry.CardType).value.ToString();
        }
    }
}

[System.Serializable]
public struct StatDisplayEntry
{
    public StatType CardType;
    public Text TextDisplay;
    public Image Icon;
}