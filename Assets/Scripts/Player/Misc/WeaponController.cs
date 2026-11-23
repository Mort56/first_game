using System;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class WeaponController : MonoBehaviour
{
    [SerializeField] PlayerStatsController playerStatsSO;
    [SerializeField] List<WeaponComponents> weapons;
    [SerializeField] float timeBetweenAttack;
    [SerializeField] WeaponDatabase weaponDatabase;
    private WeaponComponents _currentWeaponComponent;
    private IAttacker _attackScript;
    private WaitForSeconds _weaponAttackCooldown;
    private WaitForSeconds _timeBetweenAttack;
    private Stat _cooldown;
    private Stat _scale;
    private Stat _count;

    public Weapon Data { get; private set; }

    public event Action<Weapon> onStatsChanged;

    private void Awake()
    {
        Data = GameManager.Instance.currentWeapon;
        playerStatsSO.WeaponInitial(Data);
        StatsInitial();
        _weaponAttackCooldown = new WaitForSeconds(_cooldown.value);
        _timeBetweenAttack = new WaitForSeconds(timeBetweenAttack);
        ChooseCurrentWeaponComponent();
    }

    private void Start()
    {
        onStatsChanged(Data);
        StartCoroutine(weaponAttackCoroutine());
    }

    private void ChooseCurrentWeaponComponent()
    {
        _currentWeaponComponent = weapons.FirstOrDefault(s => s.name == Data.Name);
        _attackScript = _currentWeaponComponent.currentWeapon.GetComponent<IAttacker>();
    }

    private void StatsInitial()
    {
        _cooldown = playerStatsSO.Get(StatType.AttackCooldown);
        _count = playerStatsSO.Get(StatType.Count);
        _scale = playerStatsSO.Get(StatType.Scale);
    }

    private void OnEnable()
    {
        _scale.onValueChanged += _scale_onValueChanged;
        _cooldown.onValueChanged += _cooldown_onValueChanged;
    }

    private void _cooldown_onValueChanged(float obj)
    {
        _weaponAttackCooldown = new WaitForSeconds(_cooldown.value);
    }

    private void _scale_onValueChanged(float obj)
    {
        _currentWeaponComponent.transform.localScale = new Vector3(_scale.value, _scale.value, 0f);
    }

    private void OnDisable()
    {
        _scale.onValueChanged -= _scale_onValueChanged;
        _cooldown.onValueChanged -= _cooldown_onValueChanged;
    }

    private IEnumerator weaponAttackCoroutine()
    {
        while (true)
        {
            yield return _weaponAttackCooldown;
            for (var i = 0; i < (int)_count.value; i++)
            {
                if (_attackScript != null)
                {
                    _attackScript.Attack();
                }
                yield return _timeBetweenAttack;
            }
        }
    }
}

[System.Serializable]
public struct WeaponComponents
{
    public Transform transform;
    public GameObject currentWeapon;
    public string name;
}