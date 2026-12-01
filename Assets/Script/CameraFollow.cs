using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance;

    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10);

    private Vector3 currentBase;
    private Vector3 shakeOffset;
    private float shakeTimer;
    private float shakeMagnitude;

    void Awake()
    {
        Instance = this;
        currentBase = transform.position;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            currentBase = Vector3.Lerp(currentBase, desiredPosition, smoothSpeed);
        }

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.unscaledDeltaTime;
            shakeOffset = (Vector3)(Random.insideUnitCircle * shakeMagnitude);
        }
        else
        {
            shakeOffset = Vector3.zero;
        }

        transform.position = currentBase + shakeOffset;
    }

    public void Shake(float duration, float magnitude)
    {
        shakeTimer = duration;
        shakeMagnitude = magnitude;
    }
}