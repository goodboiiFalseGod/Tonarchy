using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class HexHealthInitializeSystem : IEcsInitSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Health> _healthPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _healthPool = world.GetPool<Health>();

            _filter = world.Filter<Hexagon>().End();

            foreach(int hexEntity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(hexEntity);

                _healthPool.Add(hexEntity);

                ref Health health = ref _healthPool.Get(hexEntity);
                health.Max = 10;
                health.Current = health.Max;
            }
        }
    }
}
