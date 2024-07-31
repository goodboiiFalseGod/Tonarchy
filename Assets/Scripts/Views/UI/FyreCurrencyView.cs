using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class FyreCurrencyView : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _text;
        // TODO Remove after fix bug with TextMeshPro on iOS
        [SerializeField]
        private Text _text1;

        public void SetCurrency(float value)
        {
            _text.text = value.ToString();
            // TODO Remove after fix bug with TextMeshPro on iOS
            _text1.text = value.ToString();
        }
    }
}