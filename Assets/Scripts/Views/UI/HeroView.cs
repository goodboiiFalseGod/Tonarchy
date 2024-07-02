using TMPro;
using Tonarchy.MiniGame.Api.Http.DTO;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class HeroView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _textMeshPro;

        public void UpdateView(HeroDTO hero)
        {
            string text = hero.Name + " " 
                + hero.Resources.Protection + " " 
                + hero.Resources.Enlightenment + " " 
                + hero.Resources.Vivacity;

            _textMeshPro.text = text;
        }
    }
}
