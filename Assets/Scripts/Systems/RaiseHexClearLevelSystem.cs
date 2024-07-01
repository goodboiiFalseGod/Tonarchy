using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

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

                health.Current = Mathf.Clamp(health.Current - 1, 0, health.Max);

                _healthChangedPool.Add(entity);
            }
        }
    }
}
