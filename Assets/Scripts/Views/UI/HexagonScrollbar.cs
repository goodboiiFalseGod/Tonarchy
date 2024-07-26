using System;
using System.Collections.Generic;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonScrollbar : MonoBehaviour
    {
        [SerializeField] private GameObject _content;
        [SerializeField] private HexagonBarElement _elementPrefab;
        [SerializeField] private List<HexagonPrefab> _hexagonPrefabs;
        
        private List<HexagonBarElement> _instances;

        public Action<HexagonPrefab> ElementClicked;
        
        private void Awake()
        {
            _instances = new List<HexagonBarElement>();
            
            foreach (HexagonPrefab hexagonPrefab in _hexagonPrefabs)
            {
                HexagonBarElement barElement = Instantiate(_elementPrefab, _content.transform);
                barElement.Initialize(hexagonPrefab);
                _instances.Add(barElement);
                barElement.Clicked += OnElementClicked;
            }
            
            ClearSelection();
        }

        private void OnElementClicked(HexagonPrefab hexagonPrefab, HexagonBarElement clickedbarElement)
        {
            ClearSelection();
            
            clickedbarElement.SetSelection(true);
            ElementClicked?.Invoke(hexagonPrefab);
        }

        public void ClearSelection()
        {
            foreach (HexagonBarElement barElement in _instances)
            {
                barElement.SetSelection(false);
            }
        }
    }
}