using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class LevelInitializeSystem : IEcsInitSystem
    {
        private EcsPool<Level> _levelPool;
        private EcsFilter _filter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _levelPool = world.GetPool<Level>();
            _filter = world.Filter<Hexagon>().End();

            foreach (int hexEntity in _filter)
            {
                ref Level level = ref _levelPool.Add(hexEntity);
                level.Value = 1;
            }
        }
    }
}