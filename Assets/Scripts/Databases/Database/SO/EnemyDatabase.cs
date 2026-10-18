using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy Database", menuName = "Database/Enemys")]
public class EnemyDatabase : GenericDatabase<Enemy>
{
    public Enemy GetEnemyById(int id)
    {
        return items.FirstOrDefault(e => e.Id == id);
    }
}

[System.Serializable]
public class Enemy
{
    [SerializeField] private int id;
    public int Id => id;

    [SerializeField] private string name;
    public string Name => name;

    [SerializeField] private float maxHealth;
    public float MaxHealth => maxHealth;

    [SerializeField] private float shield;
    public float Shield => shield;

    [SerializeField] private float damage;
    public float Damage => damage;

    [SerializeField] private float speed;
    public float Speed => speed;

    [SerializeField] private float attackDistanceByX;
    public float AttackDistanceByX => attackDistanceByX;

    [SerializeField] private float attackDistanceByY;
    public float AttackDistanceByY => attackDistanceByY;

    [SerializeField] private float cooldown;
    public float Cooldown => cooldown;

    [SerializeField] private float spawnChance;
    public float SpawnChance => spawnChance;

    [SerializeField] private int orbCount;
    public int OrbCount => orbCount;


}