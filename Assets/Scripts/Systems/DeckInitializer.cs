using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class DeckInitializer : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            EcsPool<HexagonPrefabsList> prefabsListPool = world.GetPool<HexagonPrefabsList>();
            EcsFilter prefabsListFilter = world.Filter<HexagonPrefabsList>().End();

            foreach (int prefabsListEntity in prefabsListFilter)
            {
                ref HexagonPrefabsList hexagonPrefabsList = ref prefabsListPool.Get(prefabsListEntity);

                foreach (HexagonPrefab hexagonPrefab in hexagonPrefabsList.Prefabs)
                {
                    DeckManipulations.AddToDeck(world, hexagonPrefab, 10);
                }
            }
        }
    }
}