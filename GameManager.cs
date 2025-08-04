using UnityEngine;
using UnityEngine.UI; // atau menggunakan TMPro jika pakai TextMeshPro

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Text scoreText; // kalau pakai TMPro: public TMPro.TextMeshProUGUI scoreText;
    private int score = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Skor: " + score;
        }
    }
}
