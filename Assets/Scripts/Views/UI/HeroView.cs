using System;
using TMPro;
using Tonarchy.MiniGame.Api.Http.DTO;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class HeroView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _textMeshPro;
        [SerializeField] private Button _button;
        [SerializeField] private HeroDTO _heroDTO;

        public event Action<HeroDTO> Clicked;

        private void Start()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke(_heroDTO));
        }

        public void UpdateView(HeroDTO hero)
        {
            _heroDTO = hero;
            string text = hero.Name + "\t <sprite=0>"
                + hero.Resources.Protection + "<sprite=1>"
                + hero.Resources.Enlightenment + "<sprite=2>"
                + hero.Resources.Vivacity;

            _textMeshPro.text = text;
        }
    }
}
