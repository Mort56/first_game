using UnityEngine;

public class EnemyController : MonoBehaviour, IPoolable
{
    [SerializeField] private EnemyDatabase enemyDatabase;
    [SerializeField] private EnemyMovement enemyMovement;
    [SerializeField] private Health health;
    [SerializeField] private int id;
    public Enemy Data { get; private set; }

    public void Initialize(int id)
    {
        this.id = id; 
        Data = enemyDatabase.GetEnemyById(id);
    }

    private void Awake()
    {
        Initialize(id);
    }

    private void Start()
    {
        health.ChangeMaxValue(Data.MaxHealth, Data.Shield);
    }

    public void OnSpawn()
    {
        health.OnSpawn();
        enemyMovement.OnSpawn();
    }
}
