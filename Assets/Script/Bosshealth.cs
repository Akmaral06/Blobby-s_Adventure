using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public int maxHp = 10;
    public int hp;
    public Slider hpBar;
    public AudioClip hitClip;
    public AudioClip winClip;
    public string nextScene = "Win";

    [Header("Juice")]
    public GameObject hitFx;
    public GameObject deathFx;

    private SpriteRenderer sr;
    private AudioSource src;
    private SpriteFlash flash;
    private bool dead;

    public bool Phase2 { get { return hp <= maxHp / 2; } }
    public bool IsDead { get { return dead; } }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        src = GetComponent<AudioSource>();
        flash = GetComponent<SpriteFlash>();
        hp = maxHp;
    }

    public void TakeDamage(int dmg)
    {
        if (dead) return;

        hp -= dmg;
        if (hpBar != null) hpBar.value = Mathf.Max(hp, 0);
        SFX.Play(src, hitClip);

        if (hitFx != null)
            Instantiate(hitFx, transform.position, Quaternion.identity);
        if (flash != null)
            flash.Flash();
        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.2f, 0.12f);
        if (HitStop.Instance != null)
            HitStop.Instance.Do(0.05f);

        if (hp <= 0)
            StartCoroutine(Die());
    }

    IEnumerator Die()
    {
        dead = true;
        sr.color = Color.gray;
        SFX.Play(src, winClip);

        if (deathFx != null)
            Instantiate(deathFx, transform.position, Quaternion.identity);

        foreach (Hazard h in FindObjectsByType<Hazard>(FindObjectsSortMode.None))
            Destroy(h.gameObject);

        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(nextScene);
    }
}