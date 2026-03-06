using UnityEngine;
using System.Collections;

public class RocketPowerUp : MonoBehaviour
{
    [Header("Roket Ayarları")]
    [SerializeField] private float rocketSpeed = 25f;
    [SerializeField] private float rocketDuration = 3f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ActivateRocket(other.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ActivateRocket(collision.gameObject);
        }
    }

    private void ActivateRocket(GameObject player)
    {
        Debug.Log("ROKET! Oyuncu uçuyor.");

        PlayerController playerController = player.GetComponent<PlayerController>();
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();

        if (playerRb != null && playerController != null)
        {
            playerController.StartCoroutine(RocketFlight(playerRb, playerController));
        }

        Destroy(gameObject);
    }

    private IEnumerator RocketFlight(Rigidbody2D rb, PlayerController controller)
    {
        float originalGravity = rb.gravityScale;
        
        rb.gravityScale = 0f;
        controller.SetRocketMode(true);

        float elapsed = 0f;
        while (elapsed < rocketDuration)
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                break;
            }

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rocketSpeed);
            elapsed += Time.deltaTime;
            yield return null;
        }

        rb.gravityScale = originalGravity;
        controller.SetRocketMode(false);

        Debug.Log("Roket bitti, normal moda dönüldü.");
    }
}
