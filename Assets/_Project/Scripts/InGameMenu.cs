using TMPro;
using UnityEngine;

public class InGameMenu : Menu
{
    [SerializeField] private TextMeshProUGUI scoreLabel;

    private int score;

    private void OnEnable()
    {
        PlayerController.OnPlayerPassedObstacle += AddScore;
    }

    private void OnDisable()
    {
        PlayerController.OnPlayerPassedObstacle += AddScore;
    }

    private void AddScore()
    {
        score++;
        scoreLabel.text = score.ToString();
    }
}
