using System.Collections.Generic;
using UnityEngine;

public class PlayerStatsController : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStatsSO;
    [SerializeField] private UpgradeCardVisual upgradeCardVisual;

    private Weapon weapon;
    private Dictionary<StatType, Stat> _stats = new Dictionary<StatType, Stat>();

    private void Awake()
    {
        _stats.Add(StatType.Luck, new Stat(playerStatsSO.Luck));
        _stats.Add(StatType.Health, new Stat(playerStatsSO.Health));
        _stats.Add(StatType.Magnetism, new Stat(playerStatsSO.Magnetism));
        _stats.Add(StatType.Stamina, new Stat(playerStatsSO.Stamina));
        _stats.Add(StatType.Vampirism, new Stat(playerStatsSO.Vampirism));
        _stats.Add(StatType.Shield, new Stat(playerStatsSO.Shield));
        _stats.Add(StatType.Speed, new Stat(playerStatsSO.Speed));
        _stats.Add(StatType.AttackCooldown, new Stat(0, true));
        _stats.Add(StatType.Damage, new Stat(0));
        _stats.Add(StatType.Count, new Stat(0));
        _stats.Add(StatType.Scale, new Stat(0));
    }

    private void OnEnable()
    {
        upgradeCardVisual.OnClickCard += UpgradeCardVisual_OnClickCard; 
    }

    private void UpgradeCardVisual_OnClickCard(object sender, UpgradeCardEventArgs e)
    {
        Apply(e.Component, e.Value);
    }

    private void OnDisable()
    {
        upgradeCardVisual.OnClickCard -= UpgradeCardVisual_OnClickCard;
    }

    public void WeaponInitial(Weapon weapon)
    {
        this.weapon = weapon;
        _stats[StatType.Scale].Set(weapon.Scale);
        _stats[StatType.AttackCooldown].Set(weapon.Cooldown);
        _stats[StatType.Damage].Set(weapon.Damage);
        _stats[StatType.Count].Set(weapon.Count);

    }

    private void Apply(StatType type, float amount)
    {
        var stat = _stats[type];
        if (stat.lowerIsBetter)
            stat.Add(-amount);
        else
            stat.Add(amount);
    }

    public Stat Get(StatType type)
    {
        return _stats[type];
    }
}