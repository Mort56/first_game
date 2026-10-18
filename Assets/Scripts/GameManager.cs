using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static Weapon? currentWeapon { get; private set; }

    public static void Initial(Weapon weapon)
    {
        currentWeapon = weapon;
    }
}
