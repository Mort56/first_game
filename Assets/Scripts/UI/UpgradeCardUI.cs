using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class UpgradeCardUI : MonoBehaviour
{
    [SerializeField] private List<CanvasGroup> upgradeCards;
    [SerializeField] private UpgradeCardVisual upgradeCardVisual;
    [SerializeField] private GameObject upgradeCardsPanel;
    private Sequence sequence;

    private void Awake()
    {
        sequence = DOTween.Sequence();
    }

    private void OnEnable()
    {
        ExperienceBar.onBarFilledUp += ExperienceBar_onBarFilledUp;
        upgradeCardVisual.OnClickCard += UpgradeCardVisual_OnClickCard;
    }

    private void UpgradeCardVisual_OnClickCard(object sender, System.EventArgs e)
    {
        DisableCardsTween();
    }

    private void ExperienceBar_onBarFilledUp(object sender, System.EventArgs e)
    {
        upgradeCardsPanel.SetActive(true);
        foreach (var card in upgradeCards)
        {
            card.gameObject.SetActive(true);
        }
        EnableCardsTween();
    }

    private void OnDisable()
    {
        ExperienceBar.onBarFilledUp -= ExperienceBar_onBarFilledUp;
        upgradeCardVisual.OnClickCard -= UpgradeCardVisual_OnClickCard;
    }


    private void EnableCardsTween()
    {
        sequence?.Kill();
        sequence = DOTween.Sequence();
        sequence.SetUpdate(true);

        Time.timeScale = 0f;

        foreach (var card in upgradeCards)
        {
            card.transform.localScale = Vector3.zero;
            sequence.Append(card.transform.DOScale(1f, 0.5f));
        }

        sequence.AppendInterval(0.10f);
    }

    private void DisableCardsTween()
    {
        sequence?.Kill();
        sequence = DOTween.Sequence();
        sequence.SetUpdate(true);
        
        sequence.Append(upgradeCardsPanel.transform.DOScale(1.2f, 0.5f));
        sequence.Append(upgradeCardsPanel.transform.DOScale(0f, 0.5f));

        sequence.OnComplete(() =>
        {
            foreach (var card in upgradeCards)
            {
                card.transform.localScale = Vector3.zero;
                card.gameObject.SetActive(false);
            }
            upgradeCardsPanel.transform.localScale = Vector3.one;
            upgradeCardsPanel.SetActive(false);
            Time.timeScale = 1f;
        });
    }

}