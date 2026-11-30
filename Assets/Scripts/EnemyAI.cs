using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Patrulla")]
    public Transform[] waypoints;
    public float moveSpeed = 3f;

    [Header("Referencias")]
    public GameObject visionCone;
    public Sprite deadSprite;

    private Rigidbody2D rb;
    private Weapon weapon;
    private Health health;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Light2D flashLight;

    private Transform player;
    private bool playerInSight = false;
    private bool cameraAlert = false;
    private bool isDead = false;

    private Vector2 moveDir;
    private Vector2 startPos;
    private Stack<Vector2> returnPath = new Stack<Vector2>();
    private int waypointIndex = 0;
    private bool goingBack = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        weapon = GetComponentInChildren<Weapon>();
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        flashLight = GetComponentInChildren<Light2D>();

        if (health != null) health.OnDeath.AddListener(OnDeath);

    }

    private void Start()
    {
        startPos = transform.position;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    private void Update()
    {
        if (isDead) return;

        if (playerInSight && player != null)
        {
            moveDir = Vector2.zero;
            Vector2 dirToPlayer = (Vector2)player.position - rb.position;
            transform.up = -dirToPlayer;

            if (weapon != null) weapon.Shoot();
        }
        else if (cameraAlert && player != null)
        {
            
            if (returnPath.Count == 0 || Vector2.Distance(rb.position, returnPath.Peek()) > 0.8f)
            {
                returnPath.Push(rb.position);
            }
            MoveTowards(player.position);
        }

        else if (returnPath.Count > 0)
        {
            Vector2 puntoAnterior = returnPath.Peek();

            if (Vector2.Distance(rb.position, puntoAnterior) < 0.25f)
            {
                returnPath.Pop();
            }
            else
            {
                MoveTowards(puntoAnterior);
            }
        }
        else
        {
            Patrol();
        }

        if (animator != null) animator.SetBool("isMoving", moveDir != Vector2.zero);
    }

    private void FixedUpdate()
    {
        if (isDead || moveDir == Vector2.zero) return;

        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);
    }

    private void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0 || waypoints[0] == null)
        {
            moveDir = Vector2.zero;
            return;
        }

        Vector2 destino;

        if (waypoints.Length == 1 && goingBack)
        {
            destino = startPos;
        }
        else
        {
            destino = waypoints[waypointIndex].position;
        }
        if (Vector2.Distance(rb.position, destino) < 0.2f)
        {
            if (waypoints.Length == 1) goingBack = !goingBack;
            else waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
        else
        {
            MoveTowards(destino);
        }
    }

    private void MoveTowards(Vector2 destino)
    {
        Vector2 toTarget = destino - rb.position;
        if (toTarget.magnitude > 0.2f)
        {
            moveDir = toTarget.normalized;
            transform.up = -moveDir;
        }
        else
        {
            moveDir = Vector2.zero;
        }
    }

    public void SetCameraAlert(bool alert, Transform playerTransform = null)
    {
        cameraAlert = alert;
        if (playerTransform != null) player = playerTransform;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInSight = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInSight = false;
    }

    private void OnDeath()
    {
        isDead = true;
        moveDir = Vector2.zero;

        if (weapon != null) weapon.enabled = false;
        if (animator != null) animator.enabled = false;
        if (flashLight != null) flashLight.enabled = false;
        if (visionCone != null) visionCone.SetActive(false);

        GetComponent<Collider2D>().enabled = false;
        rb.simulated = false;

        if (spriteRenderer != null && deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
            spriteRenderer.sortingOrder = 0;
        }
    }
}