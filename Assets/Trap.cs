using UnityEngine;

public class Trap : MonoBehaviour
{
    [Header("Efekt Ayarları")]
    [SerializeField] private bool destroyOnHit = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!ShouldTrigger(other.gameObject))
            {
                return;
            }
            TriggerTrap();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!ShouldTrigger(collision.gameObject))
            {
                return;
            }
            TriggerTrap();
        }
    }

    private bool ShouldTrigger(GameObject playerObj)
    {
        PlayerController player = playerObj.GetComponent<PlayerController>();
        
        if (player != null && player.IsProtected)
        {
            return false;
        }

        Rigidbody2D playerRb = playerObj.GetComponent<Rigidbody2D>();
        if (playerRb != null && playerRb.linearVelocity.y > 0.1f)
        {
            return false;
        }

        return true;
    }

    private void TriggerTrap()
    {
        Debug.Log("KAPAN! Oyuncu öldü.");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }

        if (destroyOnHit)
        {
            Destroy(gameObject);
        }
    }
}
