using UnityEngine;
using UnityEngine.InputSystem;
public class Door : MonoBehaviour
{
    [Header("Sprite de Puerta Abierta")]
    public Sprite openDoorSprite;

    [Header("Referencias visuales")]
    public SpriteRenderer spriteRenderer;
    public Collider2D doorCollider;

    private bool playerInRange = false;
    private bool isOpen = false;

    void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (doorCollider == null) doorCollider = GetComponentInChildren<Collider2D>();
    }

    void Update()
    {
        if (!isOpen && playerInRange && KeyCard.hasKeyCard)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                OpenDoor();
            }
        }
    }

    void OpenDoor()
    {
        isOpen = true;

        transform.Rotate(0,0, 90);

        if (openDoorSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = openDoorSprite;
        }

        if (doorCollider != null)
        {
            doorCollider.enabled = false;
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
