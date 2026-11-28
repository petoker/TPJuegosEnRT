using UnityEngine;
using UnityEngine.InputSystem;

public class WinCondition : MonoBehaviour
{
    // Contador de objetos
    public static int remainingItems = 0;

    public GameObject victoryScreen;

    private bool playerInRange = false;

    void Awake()
    {
        remainingItems++;
    }

    void OnDestroy()
    {
        remainingItems--;
    }
    void Update()
    {
        if (playerInRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Collect();
        }
    }
    private void Collect()
    {
        if (remainingItems <= 1)
        {
            GameManager.instance.WinGame();
        }

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
