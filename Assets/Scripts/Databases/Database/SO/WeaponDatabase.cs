using UnityEngine;

[CreateAssetMenu(fileName = "new Weapon Databases", menuName = "Database/Weapons")]
public class WeaponDatabase : GenericDatabase<Weapon>
{
    public Weapon GetWeaponById(int id)
    {
        return items.Find(weapon => weapon.Id == id);
    }
}

[System.Serializable]
public class Weapon
{
    [SerializeField] private int id;
    public int Id => id;

    [SerializeField] private string name;
    public string Name => name;

    [SerializeField] private float damage;
    public float Damage => damage;

    [SerializeField] private int count;
    public int Count => count;

    [SerializeField] private float cooldown;
    public float Cooldown => cooldown;

    [SerializeField] private float scale;
    public float Scale => scale;
}

public enum WeaponType
{
    Sword,
    Spear
}