using TMPro;
using UnityEngine;
using System;
using DG.Tweening;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class LevelUpButtonView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Button _button;
        [SerializeField] private Image _image;

        private float _currentTransparency = 1;
        
        public event Action Clicked;

        private void Start()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void SetText(int nextLevel, int price)
        {
            _text.text = "Level up to " + nextLevel.ToString() + " for " + price.ToString();
        }

        public void SetTransparency(float value)
        {
            if (value == _currentTransparency) return;
            
            _image.DOFade(value, 0);

            _currentTransparency = value;
        }
    }
}