using System;
using UnityEngine;

public class GameEvents
{
    public static event Action<int,int> OnCellClicked;
    public static event Action OnBotButtonClick;
    public static event Action OnFriendButtonClick;

    public static void RaiseCellClicked(int row, int col)
    {
        OnCellClicked?.Invoke(row, col);
    }

    public static void RaiseOnBotButtonClick()
    {
        OnBotButtonClick?.Invoke();
    }

    public static void RaiseOnFriendButtonClick()
    {
        OnFriendButtonClick?.Invoke();
    }

}
