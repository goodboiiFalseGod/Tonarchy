using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.UI
{
    public class ClaimHexScrollbar : HexagonScrollbarBase
    {
        private EcsWorld _world;
        private List<HexagonBarElement> _instances;
        
        public override void Initialize(EcsWorld world)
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
                    var barElement = Instantiate(_hexagonBarElementPrefab, _content.transform);
                    barElement.Initialize(hexagonPrefab);
                    _instances.Add(barElement);
                    barElement.SetCount(0);
                }
            }
        }

        public void UpdateHexagons()
        {
            foreach (var hexagonBarElement in _instances)
            {
                ref var claimItem = ref DeckManipulations<ClaimItem>.FindDeckItem(_world, hexagonBarElement.HexagonPrefab);
                hexagonBarElement.SetCount(claimItem.Count);

                if (claimItem.Count == 0)
                {
                    hexagonBarElement.gameObject.SetActive(false);
                    continue;
                }
                
                hexagonBarElement.gameObject.SetActive(true);
            }
        }
    }
}