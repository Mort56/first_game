using UnityEngine;

public class Player : MonoBehaviour
{
    private static readonly int HorizontalHash = Animator.StringToHash("horizontal");
    private static readonly int VerticalHash = Animator.StringToHash("vertical");
    private static readonly int GetUpHash = Animator.StringToHash("getUp");
    private static readonly int SpeedHash = Animator.StringToHash("speed");
    [SerializeField] private float defaultSpeed = 5f;
    [SerializeField] private float speedMultiplier = 1.4f;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private WeaponController activeWeapon;
    [SerializeField] private Health health;
    [SerializeField] private float damage;
    [SerializeField] private float luck;
    [SerializeField] private Stamina stamina;
    [SerializeField] private float vampirism;
    private bool _canMove = false;
    private Vector2 _lastDirection;
    private Vector2 _movement;
    private float _speed;

    public WeaponController ActiveWeapon => activeWeapon;
    public Stamina PlayerStamina => stamina;
    public float Vampirism => vampirism;
    public float Speed => defaultSpeed;
    public float Damage => damage;
    public float Luck => luck;
    public Health PlayerHealth => health;
    public static Player Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        _speed = defaultSpeed;
        if (_canMove)
        {
            _movement.x = Input.GetAxisRaw("Horizontal");
            _movement.y = Input.GetAxisRaw("Vertical");
        }

        if (stamina.IsRun)
        {
            _speed *= speedMultiplier;
        }

        if (_movement.sqrMagnitude > 0f)
        {
            _lastDirection = _movement.normalized;
            activeWeapon.ChangeTransform(_lastDirection);
        }

        if (Input.anyKeyDown && !_canMove)
            animator.SetTrigger(GetUpHash);
    }

    private void FixedUpdate()
    {
        animator.SetFloat(HorizontalHash, _lastDirection.x);
        animator.SetFloat(VerticalHash, _lastDirection.y);
        rb.linearVelocity = _movement.normalized * _speed;
        if ((_movement.sqrMagnitude >= 0.01f) && (_speed <= defaultSpeed))
            animator.SetFloat(SpeedHash, 1);
        else if ((_movement.sqrMagnitude >= 0.01f) && (_speed > defaultSpeed))
            animator.SetFloat(SpeedHash, 2);
        else
            animator.SetFloat(SpeedHash, 0);
    }

    public void EnableMovement()
    {
        _canMove = true;
    }

    public void Increase(TypeOfComponentsChangedByUpgradeCards component, float value)
    {
        switch (component)
        {
            case TypeOfComponentsChangedByUpgradeCards.Health:
                health.Increase(component, value);
                break;

            case TypeOfComponentsChangedByUpgradeCards.Damage:
                damage += value;
                break;

            case TypeOfComponentsChangedByUpgradeCards.Speed:
                defaultSpeed += value;
                break;

            case TypeOfComponentsChangedByUpgradeCards.Luck:
                luck += value;
                break;

            case TypeOfComponentsChangedByUpgradeCards.AttackCooldown:
                activeWeapon.Increase(component, value);
                break;

            case TypeOfComponentsChangedByUpgradeCards.Count:
                activeWeapon.Increase(component, value);
                break;

            case TypeOfComponentsChangedByUpgradeCards.Shield:
                PlayerHealth.Increase(component, value);
                break;

            case TypeOfComponentsChangedByUpgradeCards.Stamina:
                stamina.Increase(value);
                break;

            case TypeOfComponentsChangedByUpgradeCards.Vampirism:
                vampirism += value;
                break;
        }    

    }
}
