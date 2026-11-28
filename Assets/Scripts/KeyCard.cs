using UnityEngine;
using UnityEngine.InputSystem;
public class KeyCard : MonoBehaviour
{

    public static bool hasKeyCard = false;

    private bool playerInRange = false;

    void Awake()
    {
        hasKeyCard = false;
    }
    void Update()
    {
        if (playerInRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            hasKeyCard = true;
            Destroy(gameObject);
        }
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
