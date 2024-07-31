using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonScrollbar : MonoBehaviour
    {
        [SerializeField] private GameObject _content;
        [SerializeField] private HexagonBarElement _hexagonBarElementPrefab;

        private EcsWorld _world;
        private List<HexagonBarElement> _instances;

        public Action<HexagonPrefab, HexagonBarElement> ElementClicked;

        public void Initialize(EcsWorld world)
        {
            _instances = new List<HexagonBarElement>();
            _world = world;

            EcsPool<HexagonPrefabsList> prefabsListPool = _world.GetPool<HexagonPrefabsList>();
            EcsFilter prefabsListFilter = world.Filter<HexagonPrefabsList>().End();

            foreach (int prefabsListEntity in prefabsListFilter)
            {
                ref HexagonPrefabsList hexagonPrefabsList = ref prefabsListPool.Get(prefabsListEntity);
                
                foreach (HexagonPrefab hexagonPrefab in hexagonPrefabsList.Prefabs)
                {
                    HexagonBarElement barElement = Instantiate(_hexagonBarElementPrefab, _content.transform);
                    barElement.Initialize(hexagonPrefab);
                    _instances.Add(barElement);
                    barElement.SetCount(0);
                    barElement.Clicked += OnElementClicked;
                }
            }
            
            ClearSelection();
        }

        private void OnElementClicked(HexagonPrefab hexagonPrefab, HexagonBarElement clickedbarElement)
        {
            ClearSelection();
            
            clickedbarElement.SetSelection(true);
            ElementClicked?.Invoke(hexagonPrefab, clickedbarElement);
        }

        public void ClearSelection()
        {
            foreach (HexagonBarElement barElement in _instances)
            {
                barElement.SetSelection(false);
            }
        }

        private void Update()
        {
            if (_world == null)
            {
                return;
            }
            
            foreach (HexagonBarElement hexagonBarElement in _instances)
            {
                ref DeckItem deckItem = ref DeckManipulations.FindDeckItem(_world, hexagonBarElement.HexagonPrefab);
                hexagonBarElement.SetCount(deckItem.Count);

                if (deckItem.Count == 0)
                {
                    hexagonBarElement.gameObject.SetActive(false);
                    continue;
                }
                
                hexagonBarElement.gameObject.SetActive(true);
            }
        }
    }
}