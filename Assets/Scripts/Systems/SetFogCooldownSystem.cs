using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class SetFogCooldownSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _hexFilter;
        private EcsFilter _fogCooldownTableFilter;
        private EcsPool<FogCooldownTable> _fogCooldownTablePool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<Level> _levelPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _fogPool = world.GetPool<Fog>();
            _cooldownPool = world.GetPool<Cooldown>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _fogCooldownTablePool = world.GetPool<FogCooldownTable>();
            _levelPool = world.GetPool<Level>();

            _fogCooldownTableFilter = world.Filter<FogCooldownTable>().End();
            _hexFilter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Fog>().Inc<Level>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int tableEntity in _fogCooldownTableFilter)
            {
                ref FogCooldownTable fogCooldownTable = ref _fogCooldownTablePool.Get(tableEntity);
                
                foreach(int hexEntity in _hexFilter)
                {
                    ref Hexagon hex = ref _hexagonPool.Get(hexEntity);
                    ref Fog fog = ref _fogPool.Get(hexEntity);
                    ref Level level = ref _levelPool.Get(hexEntity);

                    LazyInit(hexEntity);

                    ref Cooldown cooldown = ref _cooldownPool.Get(hexEntity);

                    cooldown.Current = 0;
                    cooldown.Max = fogCooldownTable.Value[level.Value].Sec;
                }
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
