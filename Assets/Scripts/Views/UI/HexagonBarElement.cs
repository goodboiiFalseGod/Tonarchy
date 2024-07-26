using System;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonBarElement : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Button _button;
        [SerializeField] private GameObject _selection;
        private HexagonPrefab _hexagonPrefab;
        
        public event Action<HexagonPrefab, HexagonBarElement> Clicked; 

        public void Initialize(HexagonPrefab hexagonPrefab)
        {
            _image.sprite = hexagonPrefab.Sprite;
            _hexagonPrefab = hexagonPrefab;
            _button.onClick.AddListener(OnClick);
        }

        public void OnClick()
        {
            Clicked?.Invoke(_hexagonPrefab, this);
        }

        public void SetSelection(bool state)
        {
            _selection.gameObject.SetActive(state);
        }
    }
}