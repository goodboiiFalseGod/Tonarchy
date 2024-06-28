using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class RaiseHexClearLevelSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Health> _healthPool;
        private EcsPool<HealthChanged> _healthChangedPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _healthPool = world.GetPool<Health>();
            _healthChangedPool = world.GetPool<HealthChanged>();

            _filter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Health>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Health health = ref _healthPool.Get(entity);

                health.Current--;

                _healthChangedPool.Add(entity);
            }
        }
    }
}
