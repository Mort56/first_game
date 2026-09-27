using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

public class UpgradeCardVisual : MonoBehaviour
{
    [SerializeField] private UpgradeCardDatabase upgradeCardDatabase;
    [SerializeField] private List<CardSlotUI> allUpgradeCards;
    [SerializeField] private List<Sprite> rarityBorders;
    [SerializeField] private float epicChanceModifier = 5;
    [SerializeField] private int maxCardsCount = 3;
    private Rarity _currentCardRarity;
    private float _playerLuck;
    private List<float> _valuesModifier;
    private List<UpgradeCard> _currentCards;

    public event EventHandler<UpgradeCardEventArgs> OnClickCard;

    private void Awake()
    {
        _valuesModifier = new List<float>();
        _currentCards = new List<UpgradeCard>();
    }

    private void OnEnable()
    {
        ExperienceBar.onBarFilledUp += ExperienceBar_onBarFilledUp;
    }

    private void ExperienceBar_onBarFilledUp(object sender, System.EventArgs e)
    {
        SetRarityBordersForAllCards();
        SetAllCardVisual();
    }

    private void SetAllCardVisual()
    {
        var card1 = GetCardAndSetCardVisual(UnityEngine.Random.Range(100, 109), 0);
        var card2 = GetCardAndSetCardVisual(UnityEngine.Random.Range(100, 109), 1);
        var card3 = GetCardAndSetCardVisual(UnityEngine.Random.Range(100, 109), 2);
        if (card1 == card2 || card1 == card3 || card2 == card3)
            SetAllCardVisual();
        else
        {
            _currentCards.Add(card1);
            _currentCards.Add(card2);
            _currentCards.Add(card3);
        }

    }

    private void Start()
    {
        _playerLuck = Player.Instance.Luck;
    }

    private UpgradeCard GetCard(int cardId)
    {
        return (upgradeCardDatabase.Items.FirstOrDefault(card => card.Id == cardId));
    }

    private UpgradeCard GetCardAndSetCardVisual(int cardId, int cardCount)
    {
        var currentCard = GetCard(cardId);
        SetCardVisual(currentCard, cardCount);
        return currentCard;
    }

    private void SetCardVisual(UpgradeCard currentCard, int cardCount)
    {
        var _value = currentCard.Value * _valuesModifier[cardCount];
        allUpgradeCards[cardCount].Description.text = currentCard.Description +
            $"\n {currentCard.Component} + {_value}";
        allUpgradeCards[cardCount].Icon.sprite = currentCard.Icon;
    }

    private Sprite GetRarityForOneCard()
    {
        int _rand = UnityEngine.Random.Range(0, 100);

        if (_rand <= _playerLuck)
            _currentCardRarity = Rarity.legendary;
        else if (_rand <= _playerLuck * epicChanceModifier)
            _currentCardRarity = Rarity.epic;
        else
            _currentCardRarity = Rarity.common;

        return rarityBorders[(int)_currentCardRarity];
    }

    private float GetModifierByRarity(Rarity currentRarity)
    {
        switch (currentRarity)
        {
            case Rarity.common:
                return 1f;
            case Rarity.epic:
                return 1.5f;
            case Rarity.legendary:
                return 2f;
            default:
                return 1f;
        }
    }

    private void SetRarityBordersForAllCards()
    {
        for (int currentCardNumber = 0; currentCardNumber < maxCardsCount; currentCardNumber++)
        {
            allUpgradeCards[currentCardNumber].Border.sprite = GetRarityForOneCard();
            _valuesModifier.Add(GetModifierByRarity(_currentCardRarity));
        }
    }

    public void OnPlayerClickCard(int cardIndex)
    {
        var currentCard = _currentCards[cardIndex];
        _currentCards.Clear();
        OnClickCard?.Invoke(this, new UpgradeCardEventArgs(currentCard.Component, currentCard.Value * _valuesModifier[cardIndex]));
        _valuesModifier.Clear();
    }

    private void OnDisable()
    {
        ExperienceBar.onBarFilledUp -= ExperienceBar_onBarFilledUp;
    }
}

public enum Rarity
{
    legendary,
    epic,
    common
}

[System.Serializable] 
public struct CardSlotUI
{
    public Text Description;
    public Image Icon;
    public Image Border;
}