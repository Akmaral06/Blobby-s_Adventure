using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [Header("Balance data")]
    public PlayerStats stats;

    [Header("Audio (not balance numbers)")]
    public AudioClip hurtClip;
    public AudioClip healClip;
    public AudioClip deathClip;

    [Header("Juice")]
    public GameObject hitFx;
    public GameObject deathFx;

    public int hp { get; private set; }

    private bool invincible;
    private SpriteRenderer sr;
    private AudioSource src;
    private SpriteFlash flash;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        src = GetComponent<AudioSource>();
        flash = GetComponent<SpriteFlash>();
    }

    void Start()
{
    hp = stats.maxHp;

    SaveData data = SaveManager.Load();
    if (data.extraLifeBonus)
    {
        hp = stats.maxHp + 1;
        data.extraLifeBonus = false;
        SaveManager.Save(data);
        Debug.Log("[Health] Bonus HP applied: " + hp);
    }
}

    public void TakeDamage(int dmg)
    {
        if (invincible) return;

        hp -= dmg;
        Debug.Log("HP: " + hp);
        SFX.Play(src, hurtClip);

        if (hitFx != null)
            Instantiate(hitFx, transform.position, Quaternion.identity);
        if (flash != null)
            flash.Flash();
        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.15f, 0.08f);
        if (HitStop.Instance != null)
            HitStop.Instance.Do(0.05f);

        if (hp <= 0)
        {
            GameOver();
            return;
        }

        StartCoroutine(Invincibility());
    }

    public void Heal(int amount)
    {
        hp = Mathf.Min(hp + amount, stats.maxHp);
        Debug.Log("HP: " + hp);
        SFX.Play(src, healClip);
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        for (int i = 0; i < stats.invincibilityFlashes; i++)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(stats.invincibilityFlashInterval);
        }
        sr.enabled = true;
        invincible = false;
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");
        SFX.Play(src, deathClip);

        if (deathFx != null)
            Instantiate(deathFx, transform.position, Quaternion.identity);

        Invoke(nameof(ReloadScene), 1f);
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}