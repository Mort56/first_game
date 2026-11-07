using System.Collections;
using UnityEngine;

public class HealthIncrease : MonoBehaviour
{
    [SerializeField] private Health health;
    private WaitForSeconds _changeHealthTime;
    private float _changeValue;


    private void Start()
    {
        _changeValue = health.MaxHealth / 100;
        _changeHealthTime = new WaitForSeconds(1);
        StartCoroutine(TakeHealthCoroutine());
    }

    private IEnumerator TakeHealthCoroutine()
    {
        while (true)
        {
            health.TakeHealth(_changeValue);
            yield return _changeHealthTime;
        }
    }
}
