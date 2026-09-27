using UnityEngine;

public class UpgradeCardUI : MonoBehaviour
{
    [SerializeField] private GameObject UpgradeCards;
    [SerializeField] private UpgradeCardVisual upgradeCardVisual;

    private void OnEnable()
    {
        ExperienceBar.onBarFilledUp += ExperienceBar_onBarFilledUp;
        upgradeCardVisual.OnClickCard += UpgradeCardVisual_OnClickCard;
    }

    private void UpgradeCardVisual_OnClickCard(object sender, System.EventArgs e)
    {
        UpgradeCards.SetActive(false);  
        Time.timeScale = 1.0f;
    }

    private void ExperienceBar_onBarFilledUp(object sender, System.EventArgs e)
    {
        UpgradeCards.SetActive(true);
        Time.timeScale = 0f;
    }

    private void OnDisable()
    {
        ExperienceBar.onBarFilledUp -= ExperienceBar_onBarFilledUp;
        upgradeCardVisual.OnClickCard -= UpgradeCardVisual_OnClickCard;
    }
}
