using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class FogGrowthSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FogGrowthConfig _fogGrowthConfig;
        private EcsFilter _filter;
        private EcsPool<Health> _healthPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<HealthChanged> _healthChangedPool;

        public FogGrowthSystem(FogGrowthConfig fogGrowthConfig)
        {
            _fogGrowthConfig = fogGrowthConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _healthPool = world.GetPool<Health>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _healthChangedPool = world.GetPool<HealthChanged>();

            _filter = world.Filter<Health>().Inc<Cooldown>().Inc<FogGrowthData>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref FogGrowthData fogGrowthData = ref _fogGrowthDataPool.Get(entity);

                if (!CheckAvailability(entity))
                {
                    fogGrowthData.TimeFromLastTick += UnityEngine.Time.deltaTime;
                    continue;
                }

                _healthChangedPool.Add(entity);

                ref Health health = ref _healthPool.Get(entity);

                health.Current += _fogGrowthConfig.GrowthPerTick;

                fogGrowthData.TimeFromLastTick = 0;

                ref Cooldown cooldown = ref _cooldownPool.Get(entity);
            }
        }

        private bool CheckAvailability(int entity)
        {
            ref Cooldown cooldown = ref _cooldownPool.Get(entity);

            if (cooldown.Current < cooldown.Max) return false;

            ref FogGrowthData fogGrowthData = ref _fogGrowthDataPool.Get(entity);

            if (fogGrowthData.TimeFromLastTick < _fogGrowthConfig.GrowthTickTime) return false;

            ref Health health = ref _healthPool.Get(entity);

            if (health.Current >= health.Max) return false;

            return true;
        }
    }
}
