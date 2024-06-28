using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class PopCountView : MonoBehaviour
    {
        [SerializeField] private Color _positiveColor;
        [SerializeField] private Color _negativeColor;
        [SerializeField] private TextMeshPro _text;

        public void SetValue(float counter, bool active)
        {
            _text.text = counter + " pops";

            gameObject.SetActive(active);
        }
    }
}
