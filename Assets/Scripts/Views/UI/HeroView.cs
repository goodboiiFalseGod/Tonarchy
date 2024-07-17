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
        // TODO Remove after fix bug with TextMeshPro on iOS
        [SerializeField] private Text _heroName;
        [SerializeField] private Text _stat1;
        [SerializeField] private Text _stat2;
        [SerializeField] private Text _stat3;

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
            
            // TODO Remove after fix bug with TextMeshPro on iOS
            _heroName.text = hero.Name;
            _stat1.text = hero.Resources.Protection.ToString();
            _stat2.text = hero.Resources.Enlightenment.ToString();
            _stat3.text = hero.Resources.Vivacity.ToString();
        }
    }
}
