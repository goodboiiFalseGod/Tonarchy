using TMPro;
using UnityEngine;
using System;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class LevelUpButtonView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Button _button;

        public event Action Clicked;

        private void Start()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void SetText(int nextLevel, int price)
        {
            _text.text = "Level up to " + nextLevel.ToString() + " for " + price.ToString();
        }
    }
}