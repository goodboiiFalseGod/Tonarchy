using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class DeleteHexagonOnHeld : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<GridUpdated> _gridUpdatedPool;
        private EcsFilter _heldHexagonFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexagonPool = world.GetPool<Hexagon>();
            _gridUpdatedPool = world.GetPool<GridUpdated>();
            _heldHexagonFilter = world.Filter<Hexagon>().Inc<Held>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int heldHexagonEntity in _heldHexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(heldHexagonEntity);
                
                hexagon.View.DestroySelf();
                EcsWorld world = systems.GetWorld();

                DeckManipulations<DeckItem>.AddToDeck(world, hexagon.HexagonPrefab, 1);

                int newEntity = world.NewEntity();
                _gridUpdatedPool.Add(newEntity);
                
                world.DelEntity(heldHexagonEntity);
            }
        }
    }
}