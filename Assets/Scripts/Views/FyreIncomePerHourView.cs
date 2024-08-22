using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class FyreIncomePerHourView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;

        public void SetIncome(float income)
        {
            _text.text = income.ToString() + "<sprite=\"EmojiOne\" name=\"Fire\">" + "/h";
        }
    }
}