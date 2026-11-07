using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] WeaponDatabase weaponDatabase;
    [SerializeField] PlayerStatsController playerStatsSO;
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
        Initial(weaponDatabase.GetWeaponById(0));
    }

    public Weapon currentWeapon { get; private set; }

    public void Initial(Weapon weapon)
    {
        currentWeapon = weapon;
        playerStatsSO.WeaponInitial(weapon);
    }
}
