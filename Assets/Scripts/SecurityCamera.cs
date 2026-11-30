using UnityEngine;
using UnityEngine.Rendering.Universal;
public class SecurityCamera : MonoBehaviour
{
    [Header("Rotacion de Izquierda a derecha")]
    public float rotationSpeed = 30f;
    public float maxAngle = 30f;

    private float currentAngle = 0f;
    private float direction = 1f;

    [Header("luz 2D")]
    public Light2D cameraLight;
    public Color normalColor = new Color(0, 1, 0, 0.3f);
    public Color alertColor = new Color(1, 0, 0, 0.3f);

    private float baseAngle;
    private bool playerDetected = false;
    private Transform playerTransform;


    void Start()
    {

        if (cameraLight == null )
        {
            cameraLight = GetComponentInChildren<Light2D>();
        }

        if (cameraLight != null)
        {
            cameraLight.color = normalColor;
        }
    }

    void Update()
    {
        float step = rotationSpeed * direction * Time.deltaTime;
        transform.Rotate(0, 0, step);

        currentAngle += step; 

        if (currentAngle >= maxAngle)
        {
            direction = -1f;
        }
        else if (currentAngle <= -maxAngle)
        {
            direction = 1f;
        }

        if (playerDetected && playerTransform != null)
        {
            AlertAllEnemies(true, playerTransform);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerDetected = true;
            playerTransform = collision.transform;

            if (cameraLight != null)
            {
                cameraLight.color = alertColor;
            }
        }

        AlertAllEnemies(playerDetected, playerTransform);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerDetected = false;
            playerTransform = null;
        }

        if (cameraLight != null)
        {
            cameraLight.color = normalColor;
        }

        AlertAllEnemies(false, null);
    }

    private void AlertAllEnemies(bool alert, Transform player)
    {
        EnemyAI[] enemies = FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
        foreach (EnemyAI enemy in enemies)
        {
           enemy.SetCameraAlert(alert, player);
        }
    }
}
