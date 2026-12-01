using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance;
    private Coroutine running;

    void Awake()
    {
        Instance = this;
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
    }

    public void Do(float duration)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Routine(duration));
    }

    IEnumerator Routine(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        running = null;
    }
}