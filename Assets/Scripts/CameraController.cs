using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance;

    public Transform target;
    public Vector3 offset = new Vector3(0, 0, -10f);

    private float shakeTimer = 0f;
    private float shakeIntensity = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 finalPosition = target.position + offset;

        if (shakeTimer > 0f)
        {
            Vector2 randomShake = Random.insideUnitCircle * shakeIntensity;
            finalPosition.x += randomShake.x;
            finalPosition.y += randomShake.y;

            shakeTimer -= Time.deltaTime;
        }

        transform.position = finalPosition;
    }

    public void ShakeCamera(float intensity, float duration)
    {
        shakeIntensity = intensity;
        shakeTimer = duration;
    }
}