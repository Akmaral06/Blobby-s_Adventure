using System.Collections;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 8f;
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
        if (other.CompareTag("Player"))
        {
            Health health = other.GetComponent<Health>();
            if (health != null) health.TakeDamage(damage);
            ObjectPool.Instance.Release(gameObject);
            return;
        }

        if (other.CompareTag("Ground"))
            ObjectPool.Instance.Release(gameObject);
    }
}