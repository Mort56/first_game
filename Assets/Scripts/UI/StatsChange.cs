using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;

public class StatsChange : MonoBehaviour
{
    [SerializeField] private List<StatDisplayEntry> allStats;
    [SerializeField] private UpgradeCardVisual upgradeCardVisual;
    private StatDisplayEntry _currentEntry;
    private float _currentValue;

    private void OnEnable()
    {
        upgradeCardVisual.OnClickCard += UpgradeCardVisual_OnClickCard;
    }

    private void UpgradeCardVisual_OnClickCard(object sender, UpgradeCardEventArgs eventArgs)
    {
        InitialStatSetup();
        Debug.Log(eventArgs.Value);
        ChangeStatsValue(eventArgs.Component, eventArgs.Value);
    }

    private void OnDisable()
    {
        upgradeCardVisual.OnClickCard -= UpgradeCardVisual_OnClickCard;
    }

    private void ChangeStatsValue(TypeOfComponentsChangedByUpgradeCards component, float value)
    {
        _currentEntry = allStats.FirstOrDefault(s => s.CardType == component);
        _currentValue = float.Parse(_currentEntry.TextDisplay.text);
        _currentValue += value;
        _currentEntry.TextDisplay.text = "" + _currentValue;
    }

    private void InitialStatSetup()
    {
    }
}

[System.Serializable]
public struct StatDisplayEntry
{
    public TypeOfComponentsChangedByUpgradeCards CardType;
    public Text TextDisplay;
    public Image Icon;
}