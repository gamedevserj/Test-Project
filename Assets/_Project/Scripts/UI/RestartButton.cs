using UnityEngine.SceneManagement;

public class RestartButton : ButtonBase
{
    protected override void OnButtonClicked()
    {
        SceneManager.LoadScene("GameScene");
        MenusManager.Instance.SwitchMenu(MenuType.InGame);
        TimeManager.Unpause();
    }
}
