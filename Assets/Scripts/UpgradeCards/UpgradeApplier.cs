using UnityEngine;

public class UpgradeApplier : MonoBehaviour
{
    [SerializeField] private UpgradeCardVisual upgradeCardVisual;

    private void OnEnable()
    {
        upgradeCardVisual.OnClickCard += UpgradeCardVisual_OnClickCard;
    }

    private void UpgradeCardVisual_OnClickCard(object sender, UpgradeCardEventArgs e)
    {
        Player.Instance.Increase(e.Component, e.Value);
    }

    private void OnDisable()
    {
        upgradeCardVisual.OnClickCard -= UpgradeCardVisual_OnClickCard;
    }
}
