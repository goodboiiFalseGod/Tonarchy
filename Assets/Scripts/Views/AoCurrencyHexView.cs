using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class AoCurrencyHexView : MonoBehaviour
    {
        [SerializeField] private TextMeshPro _text;

        private int _currency = 0;
        
        public void SetValue(int currency)
        {
            gameObject.SetActive(currency > 0);
            if (currency == _currency) return;

            _text.text = "Collect " + currency.ToString();
            _currency = currency;
        }
    }
}