using System;
using Lean.Touch;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonBarElement : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Button _button;
        private Sprite _sprite;
        public event Action<Sprite> Clicked; 

        public void Initialize(Sprite sprite)
        {
            _image.sprite = sprite;
            _sprite = sprite;
            _button.onClick.AddListener(OnClick);
        }

        public void OnClick()
        {
            Clicked?.Invoke(_sprite);
        }
    }
}