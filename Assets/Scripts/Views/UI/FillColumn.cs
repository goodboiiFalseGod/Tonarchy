using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class FillColumn : MonoBehaviour
    {
        [SerializeField] private Image _image;
        private float _default = 0;

        private void Start ()
        {
            SetFill(_default);
        }

        public void SetFill(float fill)
        {
            _image.fillAmount = fill;
        }
    }
}
