using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using static UnityEngine.EventSystems.EventTrigger;

namespace Tonarchy.MiniGame.Systems
{
    public class SetFogCooldownSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FogGrowthConfig _fogCooldownConfig;
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Health> _healthPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;

        public SetFogCooldownSystem(FogGrowthConfig fogCooldownConfig)
        {
            _fogCooldownConfig = fogCooldownConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _healthPool = world.GetPool<Health>();
            _cooldownPool = world.GetPool<Cooldown>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();

            _filter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Health>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref Health health = ref _healthPool.Get(entity);

                LazyInit(entity);

                ref Cooldown cooldown = ref _cooldownPool.Get(entity);

                cooldown.Current = 0;

                if (health.Current <= 0)
                {
                    cooldown.Max = _fogCooldownConfig.FullCooldown;
                    continue;
                }

                cooldown.Max = _fogCooldownConfig.PartialCooldown;
            }
        }

        private void LazyInit(int entity)
        {
            if (!_cooldownPool.Has(entity))
            {
                _cooldownPool.Add(entity);
            }
            if (!_fogGrowthDataPool.Has(entity))
            {
                _fogGrowthDataPool.Add(entity);
            }
        }
    }
}
