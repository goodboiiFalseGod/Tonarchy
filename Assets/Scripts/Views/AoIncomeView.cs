using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class AoIncomeView : MonoBehaviour
    {
        [SerializeField] private Color _positiveColor;
        [SerializeField] private Color _negativeColor;
        [SerializeField] private TextMeshPro _text;

        public void SetValue(float counter)
        {
            _text.text = "<sprite=\"EmojiOne\" index=7> " + counter;

            gameObject.SetActive(counter > 0);
        }
    }
}
