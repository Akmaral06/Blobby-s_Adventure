using System.Collections;
using UnityEngine;

public class SpriteFlash : MonoBehaviour
{
    public Color flashColor = Color.white;
    public float flashDuration = 0.12f;

    private SpriteRenderer sr;
    private MaterialPropertyBlock block;
    private Coroutine running;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        float t = 0f;
        while (t < flashDuration)
        {
            t += Time.unscaledDeltaTime;
            float amount = 1f - (t / flashDuration);
            SetFlash(amount);
            yield return null;
        }
        SetFlash(0f);
        running = null;
    }

    void SetFlash(float amount)
    {
        sr.GetPropertyBlock(block);
        block.SetColor("_FlashColor", flashColor);
        block.SetFloat("_FlashAmount", amount);
        sr.SetPropertyBlock(block);
    }
}