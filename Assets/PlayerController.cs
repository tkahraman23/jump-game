using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))] 
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float moveSpeed = 10f;

    [Header("Screen Wrapping")]
    [SerializeField] private float screenWidth = 3f;

    [Header("Mobil Kontrol")]
    [SerializeField] private float touchSensitivity = 0.01f;

    [Header("Roket Koruma")]
    [SerializeField] private float postRocketProtectionTime = 1f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private float horizontalInput;
    private Vector2 touchStartPos;
    private bool isTouching;
    private bool isControllable = true;
    private bool isInRocketMode = false;
    private bool isProtected = false;

    public bool IsControllable
    {
        get => isControllable;
        set => isControllable = value;
    }

    public bool IsInRocketMode => isInRocketMode;
    public bool IsProtected => isProtected || isInRocketMode;

    public void SetRocketMode(bool active)
    {
        isInRocketMode = active;
        
        if (playerCollider != null)
        {
            if (active)
            {
                playerCollider.enabled = false;
                isProtected = true;
            }
            else
            {
                StartCoroutine(ReEnableColliderAfterDelay());
            }
        }
    }

    private IEnumerator ReEnableColliderAfterDelay()
    {
        yield return new WaitForFixedUpdate();
        
        if (playerCollider != null)
        {
            playerCollider.enabled = true;
        }

        yield return new WaitForSeconds(postRocketProtectionTime);
        isProtected = false;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (!isControllable || (GameManager.Instance != null && GameManager.Instance.IsGameOver))
        {
            horizontalInput = 0f;
            return;
        }

        HandleInput();
        HandleScreenWrapping();
    }

    private void HandleInput()
    {
        // PC: Klavye kontrolleri (A/D veya Sol/Sağ ok tuşları) - Yeni Input System
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            float left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? -1f : 0f;
            float right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f;
            horizontalInput = left + right;
        }

        // Mobil: Dokunmatik kontrol (klavye kullanılmıyorsa)
        Touchscreen touchscreen = Touchscreen.current;
        if (Mathf.Abs(horizontalInput) < 0.1f && touchscreen != null && touchscreen.primaryTouch.press.isPressed)
        {
            Vector2 touchPos = touchscreen.primaryTouch.position.ReadValue();

            if (!isTouching)
            {
                touchStartPos = touchPos;
                isTouching = true;
            }
            else
            {
                float deltaX = touchPos.x - touchStartPos.x;
                horizontalInput = Mathf.Clamp(deltaX * touchSensitivity, -1f, 1f);
            }
        }
        else
        {
            isTouching = false;
        }
    }

    private void FixedUpdate()
    {
        Vector2 vel = rb.linearVelocity;
        vel.x = horizontalInput * moveSpeed;
        rb.linearVelocity = vel;
    }

    private void HandleScreenWrapping()
    {
        Vector3 pos = transform.position;

        if (pos.x > screenWidth)
        {
            pos.x = -screenWidth;
            transform.position = pos;
        }
        else if (pos.x < -screenWidth)
        {
            pos.x = screenWidth;
            transform.position = pos;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isInRocketMode) return;
        
        if (collision.gameObject.CompareTag("Platform"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    break;
                }
            }
        }
    }

    public Rigidbody2D GetRigidbody() => rb;
}