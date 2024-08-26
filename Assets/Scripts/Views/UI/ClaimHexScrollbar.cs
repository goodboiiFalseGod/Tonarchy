using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.UI
{
    public class ClaimHexScrollbar : HexagonScrollbarBase
    {
        private EcsWorld _world;
        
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
                    var barElement = Instantiate(_hexagonBarElementPrefab, _content.transform);
                    barElement.Initialize(hexagonPrefab);
                    _instances[hexagonPrefab] = barElement;
                    barElement.SetCount(0);
                    barElement.SetSelection(false);
                    DeckManipulations<ClaimItem>.AddToDeck(_world, hexagonPrefab, 0);
                }
            }
            
            UpdateHexagons();
            DeckManipulations<ClaimItem>.DeckChanged += UpdateHexagons;
        }

        public void UpdateHexagons()
        {
            foreach (var hexagonBarElement in _instances)
            {
                ref var claimItem = ref DeckManipulations<ClaimItem>.FindDeckItem(_world, hexagonBarElement.Key);
                hexagonBarElement.Value.SetCount(claimItem.Count);

                if (claimItem.Count == 0)
                {
                    hexagonBarElement.Value.gameObject.SetActive(false);
                    continue;
                }
                
                hexagonBarElement.Value.gameObject.SetActive(true);
            }
        }
    }
}