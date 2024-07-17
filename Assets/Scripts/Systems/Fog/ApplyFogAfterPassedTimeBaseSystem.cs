using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public abstract class ApplyFogAfterPassedTimeBaseSystem : IEcsInitSystem{
        private readonly FogGrowthConfig _fogGrowthConfig;
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<AverageFog> _averageFogPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexPool;
        private EcsFilter _dirtyHexFilter;
        private EcsPool<Hexagon> _hexPool;

        protected ApplyFogAfterPassedTimeBaseSystem(FogGrowthConfig fogGrowthConfig)
        {
            _fogGrowthConfig = fogGrowthConfig;
        }

        public virtual void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            _fogPool = world.GetPool<Fog>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _averageFogPool = world.GetPool<AverageFog>();
            _dirtyHexPool = world.GetPool<DirtyHexagonsComponent>();
            _hexPool = world.GetPool<Hexagon>();

            _dirtyHexFilter = world.Filter<DirtyHexagonsComponent>().End();
            _filter = world.Filter<Fog>().Inc<Cooldown>().Inc<FogGrowthData>().Inc<Hexagon>().End();
        }

        protected void ApplyFog()
        {
            float timePassed = GetTimePassed();
            if (timePassed == 0)
            {
                return;
            }

            foreach (int entity in _filter)
            {
                ref Fog fog = ref _fogPool.Get(entity);
                ref Cooldown cooldown = ref _cooldownPool.Get(entity);
                ref FogGrowthData growthData = ref _fogGrowthDataPool.Get(entity);
                ref AverageFog averageFog = ref _averageFogPool.Has(entity) ? 
                    ref _averageFogPool.Get(entity) : ref _averageFogPool.Add(entity);

                if (fog.Current >= fog.Max)
                {
                    averageFog.Value = fog.Max;
                    continue;
                }

                float buff = timePassed - (cooldown.Max - cooldown.Current);

                if (buff < 0)
                {
                    cooldown.Current += timePassed;
                }
                else
                {
                    if (timePassed < _fogGrowthConfig.GrowthTickTime)
                    {
                        growthData.TimeFromLastTick += timePassed;
                        continue;
                    }
                    
                    float growthTickRemains = buff;
                    float fogSum = 0;

                    for (int i = 0; i < buff / _fogGrowthConfig.GrowthTickTime; i++)
                    {
                        growthTickRemains -= _fogGrowthConfig.GrowthTickTime;

                        fog.Progress += _fogGrowthConfig.GrowthPerTick - fog.Defence;

                        if (fog.Progress >= 1)
                        {
                            fog.Current++;
                            fog.Current = Mathf.Clamp(fog.Current, 0, fog.Max);

                            fog.Progress--;
                        }

                        fogSum += fog.Current;
                    }

                    growthData.TimeFromLastTick = growthTickRemains;
                    averageFog.Value = fogSum / (buff / _fogGrowthConfig.GrowthTickTime);
                }

                foreach (int dirtyHexEntity in _dirtyHexFilter)
                {
                    ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexPool.Get(dirtyHexEntity);

                    ref Hexagon hexagon = ref _hexPool.Get(entity);
                    HexagonDTO hexagonDto = hexagon.HexagonDto;

                    hexagonDto.RemainingClicks = fog.Current.ToString();

                    dirtyHexagonsComponent.UpdatedHexagons[hexagonDto.Id] = hexagonDto;
                    dirtyHexagonsComponent.LastChangeTime = 0;
                }
            }
        }

        protected abstract float GetTimePassed();
    }
}