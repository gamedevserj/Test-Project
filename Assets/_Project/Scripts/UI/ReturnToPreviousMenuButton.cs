using UnityEngine;
using UnityEngine.UI;

public class ReturnToPreviousMenuButton : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(ReturnToPreviousMenu);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(ReturnToPreviousMenu);
    }

    private void ReturnToPreviousMenu()
    {
        MenusManager.Instance.ReturnToPreviousMenu();
    }
}
