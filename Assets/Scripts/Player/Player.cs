using UnityEngine;

public class Player : MonoBehaviour
{
    private static readonly int HorizontalHash = Animator.StringToHash("horizontal");
    private static readonly int VerticalHash = Animator.StringToHash("vertical");
    private static readonly int GetUpHash = Animator.StringToHash("getUp");
    private static readonly int SpeedHash = Animator.StringToHash("speed");
    
    [SerializeField] private PlayerStatsController playerStatsSO;
    [SerializeField] private WeaponController activeWeapon;
    [SerializeField] private float speedMultiplier = 1.4f;
    [SerializeField] private Animator animator;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Stamina stamina;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Canvas playerCanvas;

    private Stat defaultSpeed;
    private Stat currentHealth;
    private Stat currentShield;
    private bool _canMove = false;
    private Vector2 _lastDirection;
    private Vector2 _movement;
    private float _speed;
    public Vector2 LastDirection => _lastDirection;


    private void Awake()
    {
        defaultSpeed = playerStatsSO.Get(StatType.Speed);
        currentHealth = playerStatsSO.Get(StatType.Health);
        currentShield = playerStatsSO.Get(StatType.Shield);
    }

    private void Start()
    { 
        playerHealth.ChangeMaxValue(currentHealth.value, currentShield.value);
    }

    private void OnEnable()
    {
        currentHealth.onValueChanged += CurrentHealth_onPlayerHealthChanged;
        currentShield.onValueChanged += CurrentHealth_onPlayerHealthChanged;
    }

    private void CurrentHealth_onPlayerHealthChanged(float obj)
    {
        playerHealth.ChangeMaxValue(currentHealth.value, currentShield.value);
    }

    private void Update()
    {
        _speed = defaultSpeed.value;
        if (_canMove)
        {
            _movement.x = PlayerInputController.Instance.MoveInput.x;
            _movement.y = PlayerInputController.Instance.MoveInput.y;
        }

        if (stamina.IsRun)
        {
            _speed *= speedMultiplier;
        }

        if (_movement.sqrMagnitude > 0f)
        {
            _lastDirection = _movement.normalized;
        }

        if (PlayerInputController.Instance.IsAnyButtonPressed && !_canMove)
            animator.SetTrigger(GetUpHash);
    }

    private void FixedUpdate()
    {
        animator.SetFloat(HorizontalHash, _lastDirection.x);
        animator.SetFloat(VerticalHash, _lastDirection.y);
        rb.linearVelocity = _movement.normalized * _speed;
        if ((_movement.sqrMagnitude >= 0.01f) && (_speed <= defaultSpeed.value))
            animator.SetFloat(SpeedHash, 1);
        else if ((_movement.sqrMagnitude >= 0.01f) && (_speed > defaultSpeed.value))
            animator.SetFloat(SpeedHash, 2);
        else
            animator.SetFloat(SpeedHash, 0);
    }

    public void EnableMovement()
    {
        _canMove = true;
        if (playerCanvas != null)
            playerCanvas.gameObject.SetActive(true);
    }

    private void OnDisable()
    {
        currentHealth.onValueChanged -= CurrentHealth_onPlayerHealthChanged;
        currentShield.onValueChanged -= CurrentHealth_onPlayerHealthChanged;
    }
}
