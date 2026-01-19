using UnityEngine;
using TMPro; // Библиотека для работы с текстом

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Чтобы к нему можно было обращаться из зон

    public TextMeshProUGUI scoreText; // Ссылка на текст на экране
    private int score = 0;

    private void Awake()
    {
        Instance = this; 
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
