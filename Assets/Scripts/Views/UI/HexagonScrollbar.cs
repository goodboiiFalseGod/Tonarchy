using System.Collections.Generic;
using System.Linq;
using Tonarchy.MiniGame.Constants;
using UnityEngine;
using Zenject;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonScrollbar : MonoBehaviour
    {
        [SerializeField] private GameObject _content;
        [SerializeField] private HexagonBarElement _elementPrefab;
        [SerializeField] private List<Sprite> _sprites;
        
        private List<HexagonBarElement> _instances;
        
        private void Awake()
        {
            _instances = new List<HexagonBarElement>();
            
            foreach (Sprite sprite in _sprites)
            {
                HexagonBarElement barElement = Instantiate(_elementPrefab, _content.transform);
                barElement.UpdateSprite(sprite);
                _instances.Add(barElement);
            }
        }
    }
}