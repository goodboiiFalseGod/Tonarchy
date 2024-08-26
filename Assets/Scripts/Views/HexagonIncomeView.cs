using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class HexagonIncomeView : MonoBehaviour
    {
        [SerializeField] private TextMeshPro _aoIncomeText;
        [SerializeField] private TextMeshPro _fyreIncomeText;
        
        public void SetValues(float ao, float fyre)
        {
            _aoIncomeText.gameObject.SetActive(true);
            _aoIncomeText.text = string.Empty;

            if (ao >= 0)
            {
                _aoIncomeText.text += "+";
                _aoIncomeText.color = Color.green;
            }
            else
            {
                _aoIncomeText.color = Color.red;
            }

            _aoIncomeText.text += ao.ToString();
            _aoIncomeText.text += "<sprite=\"EmojiOne\" name=\"AO\"> ";
            
            _fyreIncomeText.gameObject.SetActive(true);
            _fyreIncomeText.text = string.Empty;

            if (fyre >= 0)
            {
                _fyreIncomeText.text += "+";
                _fyreIncomeText.color = Color.green;
            }
            else
            {
                _fyreIncomeText.color = Color.red;
            }

            _fyreIncomeText.text += fyre.ToString();
            _fyreIncomeText.text += "<sprite=\"EmojiOne\" name=\"Fire\"> ";

            _fyreIncomeText.text += "/h";
        }

        public void Deactivate()
        {
            _aoIncomeText.gameObject.SetActive(false);
            _fyreIncomeText.gameObject.SetActive(false);
        }
    }
}