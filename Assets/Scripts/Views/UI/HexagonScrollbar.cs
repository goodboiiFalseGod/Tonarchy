using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public class HexagonScrollbar : HexagonScrollbarBase
    {
        private EcsWorld _world;

        public Action<HexagonPrefab, HexagonBarElement> ElementClicked;

        public override void Initialize(EcsWorld world)
        {
            _instances = new Dictionary<HexagonPrefab, HexagonBarElement>();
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
                    _instances[hexagonPrefab] = barElement;
                    barElement.SetCount(0);
                    barElement.Clicked += OnElementClicked;
                }
            }
            
            ClearSelection();

            UpdateBar();
            DeckManipulations<DeckItem>.DeckChanged += UpdateBar;
        }

        public void SetSelection(HexagonPrefab hexagonPrefab)
        {
            Select(hexagonPrefab, _instances[hexagonPrefab]);
        }

        private void OnElementClicked(HexagonPrefab hexagonPrefab, HexagonBarElement clickedbarElement)
        {
            Select(hexagonPrefab, clickedbarElement);
        }

        private void Select(HexagonPrefab hexagonPrefab, HexagonBarElement clickedbarElement)
        {
            ClearSelection();
            
            clickedbarElement.SetSelection(true);
            ElementClicked?.Invoke(hexagonPrefab, clickedbarElement);
        }

        public void ClearSelection()
        {
            foreach (var barElement in _instances)
            {
                barElement.Value.SetSelection(false);
            }
        }

        private void UpdateBar()
        {
            if (_world == null)
            {
                return;
            }
            
            foreach (var hexagonBarElement in _instances)
            {
                ref DeckItem deckItem = ref DeckManipulations<DeckItem>.FindDeckItem(_world, hexagonBarElement.Key);
                hexagonBarElement.Value.SetCount(deckItem.Count);

                if (deckItem.Count == 0)
                {
                    hexagonBarElement.Value.gameObject.SetActive(false);
                    continue;
                }
                
                hexagonBarElement.Value.gameObject.SetActive(true);
            }
        }
    }
}