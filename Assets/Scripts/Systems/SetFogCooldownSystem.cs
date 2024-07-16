using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Implementation;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Systems
{
    public class SetFogCooldownSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _hexFilter;
        private EcsFilter _fogCooldownTableFilter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<Level> _levelPool;

        private IBalanceService _balanceService;        
        
        public SetFogCooldownSystem(IBalanceService balanceService)
        {
            _balanceService = balanceService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _fogPool = world.GetPool<Fog>();
            _cooldownPool = world.GetPool<Cooldown>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _levelPool = world.GetPool<Level>();
            
            _hexFilter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Fog>().Inc<Level>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int hexEntity in _hexFilter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(hexEntity);
                ref Fog fog = ref _fogPool.Get(hexEntity);
                ref Level level = ref _levelPool.Get(hexEntity);

                LazyInit(hexEntity);

                ref Cooldown cooldown = ref _cooldownPool.Get(hexEntity);

                cooldown.Current = 0;
                cooldown.Max = _balanceService.FilthCooldown[level.Value - 1].Sec;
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
