using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonBarElement : MonoBehaviour
    {
        [SerializeField] private Image _image;

        public void UpdateSprite(Sprite sprite)
        {
            _image.sprite = sprite;
        }
    }
}