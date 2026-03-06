using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referanslar")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform mainCamera;

    [Header("Game Over Ayarları")]
    [SerializeField] private float fallThreshold = 5f;

    private int currentScore = 0;
    private int highScore = 0;
    private float maxPlayerY = 0f;
    private bool isGameOver = false;

    public int CurrentScore => currentScore;
    public int HighScore => highScore;
    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void Start()
    {
        FindReferences();
        ResetGame();
    }

    private void FindReferences()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main?.transform;
        }
    }

    private void Update()
    {
        if (isGameOver) return;

        UpdateScore();
        CheckGameOver();
    }

    private void UpdateScore()
    {
        if (player == null) return;

        if (player.position.y > maxPlayerY)
        {
            maxPlayerY = player.position.y;
            currentScore = Mathf.FloorToInt(maxPlayerY * 10);

            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateScore(currentScore);
            }
        }
    }

    private void CheckGameOver()
    {
        if (player == null || mainCamera == null) return;

        float cameraBottomY = mainCamera.position.y - Camera.main.orthographicSize;
        
        if (player.position.y < cameraBottomY - fallThreshold)
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(currentScore, highScore);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ResetGame()
    {
        isGameOver = false;
        currentScore = 0;
        maxPlayerY = 0f;

        if (player != null)
        {
            maxPlayerY = player.position.y;
        }
    }

    public void AddBonusScore(int bonus)
    {
        currentScore += bonus;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(currentScore);
        }
    }
}
