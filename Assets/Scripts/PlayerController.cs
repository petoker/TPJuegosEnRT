using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;

    [Header("Referencias del personaje")]
    public Transform bodyTransform;
    public Transform legsTransform;
    public Animator legsAnimator;

    [Header("Ajustes de rotacion")]
    public float bodyRotationOffset = 90f;
    public float legsRotationOffset = 90f;

    private Rigidbody2D rb;
    private Camera cam;
    private Weapon weapon;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        weapon = GetComponentInChildren<Weapon>();

        if (legsAnimator == null && legsTransform != null)
        {
            legsAnimator = legsTransform.GetComponent<Animator>();
        }
    }

    private void Start()
    {
        cam = Camera.main;
    }

    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    public void OnAttack(InputValue value)
    {
        if (Time.timeScale == 0f) return;

        if (value.isPressed && weapon != null)
        {
            weapon.Shoot();
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        RotateBodyTowardsMouse();
        UpdateLegs();
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    private void RotateBodyTowardsMouse()
    {
        Vector2 mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 lookDir = mousePos - (Vector2)bodyTransform.position;

        bodyTransform.up = -lookDir;
    }

    private void UpdateLegs()
    {
        bool isMoving = movement != Vector2.zero;

        if (legsAnimator != null)
        {
            legsAnimator.SetBool("isMoving", isMoving);
        }

        if (isMoving && legsTransform != null)
        {
            legsTransform.up = -movement;
        }
    }
}