using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public TMP_Text text;
    private float timer;

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer >= 0.5f)
        {
            float fps = 1f / Time.unscaledDeltaTime;
            text.text = Mathf.RoundToInt(fps) + " FPS";
            timer = 0f;
        }
    }
}