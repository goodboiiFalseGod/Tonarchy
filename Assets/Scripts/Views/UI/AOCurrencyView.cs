using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class AOCurrencyView : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _text;

        public void SetCurrency(int value)
        {
            _text.text = value.ToString();
        }
    }
}