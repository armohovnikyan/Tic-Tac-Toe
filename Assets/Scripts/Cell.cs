using TMPro;
using UnityEngine;

namespace GamePlay
{

    public class Cell : MonoBehaviour
    {
        public int RowIndex;
        public int ColumnIndex;
        public bool IsOccupied = false;
        public TextMeshProUGUI textComponent;

        
        public void Click()
        {
            GameEvents.RaiseCellClicked(RowIndex, ColumnIndex);    
        }


    }
}