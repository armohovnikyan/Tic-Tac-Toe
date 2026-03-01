using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace GamePlay
{

    public class GameController : MonoBehaviour
    {
        public enum PLayerState
        {
            X,
            O
        }
        [SerializeField] private Cell[] cells;
        [SerializeField] Button _restartButton;
        [SerializeField] TextMeshProUGUI _gameEndText;

        public readonly int RowCount = 3;
        public readonly int ColumnCount = 3;
        public bool IsBOT = true;

        private Cell[,] _twoSizedCells;
        private PLayerState playerstate;
        private int moveCounter = 0;
        private bool isBot;

        public void OnEnable()
        {
            GameEvents.OnCellClicked += Play;
            GameEvents.OnBotButtonClick += PlayerIsBot;
            GameEvents.OnFriendButtonClick += PLayerIsFriend;
        }

        public void OnDisable()
        {
            GameEvents.OnCellClicked -= Play;
            GameEvents.OnBotButtonClick -= PlayerIsBot;
            GameEvents.OnFriendButtonClick -= PLayerIsFriend;
        }

        void Start()
        {
            playerstate = PLayerState.X;
            int index = 0;
            _twoSizedCells = new Cell[RowCount, ColumnCount];
            for (int row = 0; row < RowCount; row++)
            {
                for (int column = 0; column < ColumnCount; column++)
                {
                    _twoSizedCells[row, column] = cells[index];
                    _twoSizedCells[row, column].RowIndex = row;
                    _twoSizedCells[row, column].ColumnIndex = column;
                    index++;
                }
            }
        }

        public void PlayerIsBot()
        {
            isBot = true;
        }

        public void PLayerIsFriend()
        {
            isBot = false;
        }

        public void Play(int rowIndex,int colIndex)
        {
            if (isBot)
                PlayingWithBot(rowIndex,colIndex);
            else
              PlayingWithFriend(rowIndex,colIndex);
        }

        private void PlayingWithBot(int rowIndex,int colIndex)
        {
            moveCounter += 2;
            if(moveCounter < cells.Length)
            {
                Move(rowIndex,colIndex);
                BotMove();
            }
            else
            {
                Move(rowIndex,colIndex);
            }
        }

        private void PlayingWithFriend(int rowIndex,int colIndex)
        {
            Move(rowIndex, colIndex);
        }

        public void Move(int rowIndex,int colIndex)
        {
            if (_twoSizedCells[rowIndex, colIndex].IsOccupied)
                return;

            _twoSizedCells[rowIndex, colIndex].textComponent.text = playerstate.ToString();
            _twoSizedCells[rowIndex, colIndex].IsOccupied = true;

            var winner = CheckWinner();
            if (winner != null)
            {
                EndGame(winner.Value);
                return;
            }

            ChangePlayerState();
        }

        public void BotMove()
        {
            if (TryMove("O"))
                return;

            if (TryMove("X"))
                return;

            int i = Random.Range(0, RowCount);
            int j = Random.Range(0, ColumnCount);

            while (_twoSizedCells[i, j].IsOccupied)
            {
                i = Random.Range(0, RowCount);
                j = Random.Range(0, ColumnCount);
            }

            _twoSizedCells[i, j].textComponent.text = "O";
            _twoSizedCells[i, j].IsOccupied = true;

            var winner = CheckWinner();
            if (winner != null)
            {
                EndGame(winner.Value);
                return;
            }

            playerstate = PLayerState.X;
        }


        private bool TryMove(string symbol)
        {
            for (int i = 0; i < RowCount; i++)
            {
                for (int j = 0; j < ColumnCount; j++)
                {
                    if (_twoSizedCells[i, j].IsOccupied)
                        continue;

                    _twoSizedCells[i, j].textComponent.text = symbol;
                    _twoSizedCells[i, j].IsOccupied = true;

                    var winner = CheckWinner();

                    if (winner != null && winner.ToString() == symbol)
                    {
                        if (symbol == "X")
                        {
                            _twoSizedCells[i, j].textComponent.text = "O";
                        }

                        var realWinner = CheckWinner();
                        if (realWinner != null)
                            EndGame(realWinner.Value);

                        playerstate = PLayerState.X;
                        return true;
                    }
                    _twoSizedCells[i, j].textComponent.text = "";
                    _twoSizedCells[i, j].IsOccupied = false;
                }
            }
            return false;
        }
        public void ChangePlayerState()
        {
            var values = (PLayerState[])Enum.GetValues(typeof(PLayerState));
            int index =  Array.IndexOf(values, playerstate);
            playerstate = values[(index + 1) % values.Length];
        }

        private PLayerState? CheckWinner()
        {
            // CheckRow
            for (int i = 0; i < RowCount; i++)
            {
                if (_twoSizedCells[i, 0].IsOccupied && _twoSizedCells[i, 0].textComponent.text == _twoSizedCells[i, 1].textComponent.text &&
                    _twoSizedCells[i, 1].textComponent.text == _twoSizedCells[i, 2].textComponent.text)
                {
                    return ParseState(_twoSizedCells[i, 0].textComponent.text);
                }
            }

            // CheckColumn
            for (int i = 0; i < ColumnCount; i++)
            {
                if (_twoSizedCells[0, i].IsOccupied && _twoSizedCells[0, i].textComponent.text == _twoSizedCells[1, i].textComponent.text &&
                    _twoSizedCells[1, i].textComponent.text == _twoSizedCells[2, i].textComponent.text)
                {
                    return ParseState(_twoSizedCells[0, i].textComponent.text);
                }
            }

            // MainDiaganal
            if (_twoSizedCells[0, 0].IsOccupied && _twoSizedCells[0, 0].textComponent.text == _twoSizedCells[1, 1].textComponent.text &&
                _twoSizedCells[1, 1].textComponent.text == _twoSizedCells[2, 2].textComponent.text)
            {
                return ParseState(_twoSizedCells[0, 0].textComponent.text);
            }

            // Secondary diagonal
            if (_twoSizedCells[0, 2].IsOccupied && _twoSizedCells[0, 2].textComponent.text == _twoSizedCells[1, 1].textComponent.text &&
                _twoSizedCells[1, 1].textComponent.text == _twoSizedCells[2, 0].textComponent.text)
            {
                return ParseState(_twoSizedCells[0, 2].textComponent.text);
            }
            return null;
        }

        private PLayerState ParseState(string value)
        {
            return (PLayerState)Enum.Parse(typeof(PLayerState), value);
        }

        private void EndGame(PLayerState winner)
        {
            _gameEndText.gameObject.SetActive(true);
            _gameEndText.text = $"Winner: {winner}";
            _restartButton.gameObject.SetActive(true);
        }

        public void RestartGame()
        {
            moveCounter = 0;
            for (int i = 0; i < RowCount; i++)
            {
                for (int j = 0; j < ColumnCount; j++)
                {
                    _twoSizedCells[i, j].IsOccupied = false;
                    _twoSizedCells[i, j].textComponent.text = "";
                    _gameEndText.text = "";
                }
            }
            _restartButton.gameObject.SetActive(false);
        }

        
    }
}