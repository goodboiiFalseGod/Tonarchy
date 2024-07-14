using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class AoCurrencyHexView : MonoBehaviour
    {
        [SerializeField] private GameObject _image;
        
        public void ToggleView(bool state)
        {
            _image.gameObject.SetActive(state);
        }
    }
}