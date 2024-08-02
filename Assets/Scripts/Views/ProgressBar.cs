using Tonarchy.MiniGame.UI;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class ProgressBar : MonoBehaviour
    {
        [SerializeField] private FillColumn _fillColumn;
        [SerializeField] private RectTransform _rectTransform;

        public void SetValue(float current, float max)
        {
            _fillColumn.SetFill(current / max);
        }

        public void SetPosition(Vector2 position)
        {
            _rectTransform.position = position;
        }
    }
}