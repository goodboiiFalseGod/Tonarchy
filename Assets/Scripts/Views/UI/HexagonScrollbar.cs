using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonScrollbar : MonoBehaviour
    {
        [SerializeField] private GameObject _content;
        [SerializeField] private HexagonBarElement _elementPrefab;
        [SerializeField] private List<Sprite> _sprites;
        
        private List<HexagonBarElement> _instances;

        public Action<Sprite> ElementClicked;
        
        private void Awake()
        {
            _instances = new List<HexagonBarElement>();
            
            foreach (Sprite sprite in _sprites)
            {
                HexagonBarElement barElement = Instantiate(_elementPrefab, _content.transform);
                barElement.Initialize(sprite);
                _instances.Add(barElement);
                barElement.Clicked += OnElementClicked;
            }
        }

        private void OnElementClicked(Sprite sprite)
        {
            ElementClicked?.Invoke(sprite);
        }
    }
}