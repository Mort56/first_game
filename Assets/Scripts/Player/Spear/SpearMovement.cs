using System.Collections;
using UnityEngine;

public class SpearMovement : AbstractProjectileMovement
{
    private float _angle;
    private float _rotationValuePerSecond = 720;

    protected override void OnEnable()
    {
        base.OnEnable();
        _angle = 0;
    }

    public void TurnsStart()
    {
        StartCoroutine(TurnsCoroutine());
    }

    private IEnumerator TurnsCoroutine()
    {
        while (true) 
        {
            _angle = _angle >= 360 ? 0 : _angle;
            transform.rotation = Quaternion.Euler(0, 0, _angle);
            _angle += _rotationValuePerSecond * Time.deltaTime;
            yield return null;
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.wall))
        {
            StopAllCoroutines();
            SpearSpawner.Instance.ReturnItem(this);
        }
    }

    public void SetScale(Transform transform)
    {
        this.transform.localScale = transform.localScale;
    }
}
