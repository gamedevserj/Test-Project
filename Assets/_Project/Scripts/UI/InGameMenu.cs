using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InGameMenu : Menu
{
    [SerializeField] private TextMeshProUGUI scoreLabel;
    [SerializeField] private Button pauseButton;

    private int score;

    private void OnEnable()
    {
        PlayerController.OnPlayerPassedObstacle += AddScore;
        pauseButton.onClick.AddListener(ShowPauseMenu);
    }

    private void OnDisable()
    {
        PlayerController.OnPlayerPassedObstacle += AddScore;
        pauseButton.onClick.RemoveListener(ShowPauseMenu);
    }

    private void AddScore()
    {
        score++;
        scoreLabel.text = score.ToString();
    }

    private void ShowPauseMenu()
    {
        MenusManager.Instance.SwitchMenu(MenuType.Pause);
        Time.timeScale = 0;
    }
}
