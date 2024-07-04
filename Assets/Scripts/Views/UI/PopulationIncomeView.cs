using TMPro;
using Tonarchy.MiniGame.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class PopulationIncomeView : MonoBehaviour
    {
        [SerializeField] private FillColumn _fillColumn;
        [SerializeField] private TextMeshProUGUI _textMeshProUGUI;

        public void SetValue(int current, int max)
        {
            _textMeshProUGUI.text = current.ToString();

            _fillColumn.SetFill((float)current / (float)max);
        }
    }
}
