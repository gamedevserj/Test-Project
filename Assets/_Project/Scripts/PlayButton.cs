using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : ButtonBase
{
    [SerializeField] private MenuType menuType;

    protected override void OnButtonClicked()
    {
        MenusManager.Instance.SwitchMenu(menuType, MenuSwitchType.ClearStack);
        SceneManager.LoadScene("GameScene");
        AudioManager.Instance.PlaySfx(SfxType.ButtonClick);
    }
}
