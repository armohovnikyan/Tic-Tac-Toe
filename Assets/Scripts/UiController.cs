using GamePlay;
using System;
using UnityEngine;

public class UIController : MonoBehaviour
{

    [SerializeField] private GameObject mainMenuContainer;
    public static UIController Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    public void ShowMainMenu()
    {
        mainMenuContainer.SetActive(true);
    }

    public void PlayWithBotButton()
    {
        GameEvents.RaiseOnBotButtonClick();
        mainMenuContainer.SetActive(false);
    }

    public void PlatWithFirendButton()
    {
        GameEvents.RaiseOnFriendButtonClick();
        mainMenuContainer.SetActive(false);
    }

    public void ExitButton()
    {
        Application.Quit();
    }

}