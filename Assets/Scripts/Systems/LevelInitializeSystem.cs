using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class LevelInitializeSystem : IEcsInitSystem
    {
        private EcsPool<Level> _levelPool;
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexPool;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _levelPool = world.GetPool<Level>();
            _hexPool = world.GetPool<Hexagon>();
            _filter = world.Filter<Hexagon>().End();

            foreach (int hexEntity in _filter)
            {
                ref Hexagon hexagon = ref _hexPool.Get(hexEntity);
                ref Level level = ref _levelPool.Add(hexEntity);
                level.Value = hexagon.HexagonDto.Level;
            }
        }
    }
}