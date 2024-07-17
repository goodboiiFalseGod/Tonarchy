using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class PopulationIncomeView : MonoBehaviour
    {
        [SerializeField] private FillColumn _fillColumn;
        [SerializeField] private TextMeshProUGUI _textMeshProUGUI;
        // TODO Remove after fix bug with TextMeshPro on iOS
        [SerializeField] private Text _tempText;

        public void SetValue(int current, int max)
        {
            _textMeshProUGUI.text = current.ToString();
            // TODO Remove after fix bug with TextMeshPro on iOS
            _tempText.text = current.ToString();

            _fillColumn.SetFill((float)current / (float)max);
        }
    }
}
