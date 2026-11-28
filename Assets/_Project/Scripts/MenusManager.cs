using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MenusManager : MonoBehaviour
{
    [SerializeField] private Menu mainMenu;
    [SerializeField] private Menu optionsMenu;
    [SerializeField] private Menu audioOptionMenu;
    [SerializeField] private Menu inGameMenu;
    [SerializeField] private Menu restartMenu;
    [SerializeField] private Menu pauseMenu;

    private Dictionary<MenuType, Menu> menus = new();
    private MenuType activeMenu;

    public static MenusManager Instance { get; private set; }

    private Stack<MenuType> previousMenus = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            DestroyImmediate(this);
            return;
        }

        menus.Add(MenuType.MainMenu, mainMenu);
        menus.Add(MenuType.Options, optionsMenu);
        menus.Add(MenuType.Audio, audioOptionMenu);
        menus.Add(MenuType.InGame, inGameMenu);
        menus.Add(MenuType.Restart, restartMenu);
        menus.Add(MenuType.Pause, pauseMenu);
        activeMenu = MenuType.MainMenu;

        foreach (var menu in menus)
        {
            menu.Value.Initialize();
        }

        menus[activeMenu].Switch(true);

        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void SwitchMenu(MenuType menu, MenuSwitchType switchType = MenuSwitchType.Add)
    {
        var active = menus[activeMenu];
        if (switchType == MenuSwitchType.Add)
        {
            previousMenus.Push(activeMenu);
        }
        else if (switchType == MenuSwitchType.ClearStack)
        {
            previousMenus.Clear();
        }

        active.Switch(false);
        var newMenu = menus[menu];
        newMenu.Switch(true);
        activeMenu = menu;
    }

    public void ReturnToPreviousMenu()
    {
        var prevMenu = previousMenus.Pop();
        var active = menus[activeMenu];
        active.Switch(false);
        var newMenu = menus[prevMenu];
        newMenu.Switch(true);
        activeMenu = prevMenu;
    }

    private void SwitchMenus()
    {

    }

    private void OnEnable()
    {
        PlayerController.OnPlayerDied += OnPlayerDied;
    }

    private void OnDisable()
    {
        PlayerController.OnPlayerDied -= OnPlayerDied;
    }

    private void OnPlayerDied()
    {
        SwitchMenu(MenuType.Restart);
    }
}
