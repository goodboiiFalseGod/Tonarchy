using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class InitializePrefabsListSystem : IEcsInitSystem
    {
        private readonly HexagonPrefabsInitializer _hexagonPrefabsInitializer;

        public InitializePrefabsListSystem(HexagonPrefabsInitializer hexagonPrefabsInitializer)
        {
            _hexagonPrefabsInitializer = hexagonPrefabsInitializer;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            int newEntity = world.NewEntity();

            EcsPool<HexagonPrefabsList> prefabsListPool = world.GetPool<HexagonPrefabsList>();

            ref HexagonPrefabsList hexagonPrefabsList = ref prefabsListPool.Add(newEntity);

            hexagonPrefabsList.Prefabs = _hexagonPrefabsInitializer.HexagonPrefabs;
        }
    }
}