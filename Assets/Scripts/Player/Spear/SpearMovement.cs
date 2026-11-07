using System.Collections;

public class SpearMovement : AbstractProjectileMovement
{
    private float _angle;
    private float _rotationValue = 12f;
    public void TurnsStart()
    {
        StartCoroutine(TurnsCoroutine());
    }

    private IEnumerator TurnsCoroutine()
    {
        while (true) 
        {
            _angle = _angle >= 360 ? 0 : _angle;
            transform.rotation = UnityEngine.Quaternion.Euler(0, 0, _angle);
            _angle += _rotationValue;
            yield return null;
        }
    }

    protected override void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
        {
            StopAllCoroutines();
            SpearSpawner.Instance.ReturnItem(this);
        }
    }
}
