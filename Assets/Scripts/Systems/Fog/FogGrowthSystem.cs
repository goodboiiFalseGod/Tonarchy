using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FogGrowthSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FogGrowthConfig _fogGrowthConfig;
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<FogChanged> _fogChangedPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonsComponentPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _dirtyHexagonsComponentFilter;

        public FogGrowthSystem(FogGrowthConfig fogGrowthConfig)
        {
            _fogGrowthConfig = fogGrowthConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _fogChangedPool = world.GetPool<FogChanged>();
            _hexagonPool = world.GetPool<Hexagon>();

            _filter = world.Filter<Fog>().Inc<Hexagon>().Inc<Cooldown>().Inc<FogGrowthData>().End();
            
            _dirtyHexagonsComponentPool = world.GetPool<DirtyHexagonsComponent>();
            _dirtyHexagonsComponentFilter = world.Filter<DirtyHexagonsComponent>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                ref FogGrowthData fogGrowthData = ref _fogGrowthDataPool.Get(entity);

                if (!CheckAvailability(entity))
                {
                    fogGrowthData.TimeFromLastTick += Time.deltaTime;
                    continue;
                }

                if (!_fogChangedPool.Has(entity))
                {
                    _fogChangedPool.Add(entity);
                }

                ref Fog fog = ref _fogPool.Get(entity);
                fog.Progress += _fogGrowthConfig.GrowthPerTick - fog.Defence;

                while(fog.Progress >= 1)
                {
                    if (fog.Progress >= 1)
                    {
                        fog.Current++;
                        fog.Current = Mathf.Clamp(fog.Current, 0, fog.Max);

                        fog.Progress--;
                    }
                }

                ref Hexagon hexagon = ref _hexagonPool.Get(entity);
                
                foreach (int dirtyHexagonsEntity in _dirtyHexagonsComponentFilter)
                {
                    ref DirtyHexagonsComponent dirtyHexagonsComponent =
                        ref _dirtyHexagonsComponentPool.Get(dirtyHexagonsEntity);

                    dirtyHexagonsComponent.UpdatedHexagons[hexagon.Id] = hexagon.HexagonDto;
                    dirtyHexagonsComponent.LastChangeTime = 0;
                }

                fogGrowthData.TimeFromLastTick = 0;
            }
        }

        private bool CheckAvailability(int entity)
        {
            ref Cooldown cooldown = ref _cooldownPool.Get(entity);

            if (cooldown.Current < cooldown.Max)
            {
                return false;
            }

            ref FogGrowthData fogGrowthData = ref _fogGrowthDataPool.Get(entity);

            if (fogGrowthData.TimeFromLastTick < _fogGrowthConfig.GrowthTickTime)
            {
                return false;
            }

            ref Fog fog = ref _fogPool.Get(entity);

            return fog.Current < fog.Max;
        }
    }
}
