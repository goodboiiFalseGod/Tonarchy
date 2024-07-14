using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class AOIncomeView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;

        public void SetIncome(float income)
        {
            _text.text = income.ToString() + "/m";
        }
    }
}