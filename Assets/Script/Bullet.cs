using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float direction = 1f;
    public int damage = 1;

    private Coroutine releaseRoutine;

    void OnEnable()
    {
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(direction * speed, 0f);
        releaseRoutine = StartCoroutine(ReleaseAfter(3f));
    }

    void OnDisable()
    {
        if (releaseRoutine != null) StopCoroutine(releaseRoutine);
    }

    IEnumerator ReleaseAfter(float t)
    {
        yield return new WaitForSeconds(t);
        ObjectPool.Instance.Release(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        BossHealth boss = other.GetComponentInParent<BossHealth>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
            ObjectPool.Instance.Release(gameObject);
            return;
        }

        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
            ObjectPool.Instance.Release(gameObject);
            return;
        }

        if (other.CompareTag("Ground"))
            ObjectPool.Instance.Release(gameObject);
    }
}