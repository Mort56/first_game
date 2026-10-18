using UnityEngine;

[CreateAssetMenu(fileName = "new PlayerStats Databases", menuName = "Database/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [SerializeField] private float health;
    public float Health => health;

    [SerializeField] private float shield;
    public float Shield => shield;

    [SerializeField] private float vampirism;
    public float Vampirism => vampirism;

    [SerializeField] private float luck;
    public float Luck => luck;

    [SerializeField] private float speed;
    public float Speed => speed;

    [SerializeField] private float magnetism;
    public float Magnetism => magnetism;

    [SerializeField] private float stamina;
    public float Stamina => stamina;
}