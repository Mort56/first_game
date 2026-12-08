using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCardVisual : MonoBehaviour
{
    [SerializeField] private UpgradeCardDatabase upgradeCardDatabase;
    [SerializeField] private List<CardSlotUI> allUpgradeCards;
    [SerializeField] private List<Sprite> rarityBorders;
    [SerializeField] private PlayerStatsController playerStatsSO;
    [SerializeField] private float epicChanceModifier = 5f;
    [SerializeField] private int maxCardsCount = 3;

    private readonly List<UpgradeCardEventArgs> _shownCards = new List<UpgradeCardEventArgs>();

    public event System.EventHandler<UpgradeCardEventArgs> OnClickCard;

    private void OnEnable()
    {
        ExperienceBar.onBarFilledUp += ExperienceBar_onBarFilledUp;
    }

    private void OnDisable()
    {
        ExperienceBar.onBarFilledUp -= ExperienceBar_onBarFilledUp;
    }

    private void ExperienceBar_onBarFilledUp(object sender, System.EventArgs e)
    {
        ShowNewCards();
    }

    private void ShowNewCards()
    {
        _shownCards.Clear();

        var candidates = new List<UpgradeCard>(upgradeCardDatabase.Items);
        int slotsCount = Mathf.Min(maxCardsCount, allUpgradeCards.Count, candidates.Count);

        for (int i = 0; i < slotsCount; i++)
        {

            int index = Random.Range(0, candidates.Count);
            UpgradeCard card = candidates[index];
            candidates.RemoveAt(index);

            Rarity rarity = RollRarity();
            float finalValue = card.Value * GetModifierByRarity(rarity);

            _shownCards.Add(new UpgradeCardEventArgs(card.Component, finalValue));
            SetSlotVisual(allUpgradeCards[i], card, rarity, finalValue);
        }
    }

    private void SetSlotVisual(CardSlotUI slot, UpgradeCard card, Rarity rarity, float finalValue)
    {
        slot.Description.text = card.Description + $"\n {card.Component} {(playerStatsSO.Get(card.Component).lowerIsBetter ? "-" : "+")} {finalValue}";
        slot.icon.sprite = card.Icon;
        slot.Border.sprite = rarityBorders[(int)rarity];
    }

    private Rarity RollRarity()
    {
        float luck = playerStatsSO.Get(StatType.Luck).value;
        int roll = Random.Range(0, 100);

        if (roll < luck)
            return Rarity.Legendary;
        if (roll < luck * epicChanceModifier)
            return Rarity.Epic;
        return Rarity.Common;
    }

    private float GetModifierByRarity(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Epic:
                return 1.5f;
            case Rarity.Legendary:
                return 2f;
            default:
                return 1f;
        }
    }

    public void OnPlayerClickCard(int cardIndex)
    {
        UpgradeCardEventArgs chosen = _shownCards[cardIndex];
        _shownCards.Clear();
        OnClickCard?.Invoke(this, chosen);
    }
}

public enum Rarity
{
    Legendary,
    Epic,
    Common
}

[System.Serializable]
public struct CardSlotUI
{
    public Text Description;
    public Image icon;
    public Image Border;
}