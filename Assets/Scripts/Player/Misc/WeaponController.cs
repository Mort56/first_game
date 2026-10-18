using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] PlayerStatsController playerStatsSO;
    private float _angle;
    public Weapon Data { get; private set; }
    
    private void Start()
    {
        Data = GameManager.currentWeapon;
        if (Data != null)
            playerStatsSO.WeaponInitial(Data);
    }

    public void ChangeTransform(Vector2 playerLastDirection)
    {
        _angle = Mathf.Atan2(playerLastDirection.y, playerLastDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, _angle);
    }

}