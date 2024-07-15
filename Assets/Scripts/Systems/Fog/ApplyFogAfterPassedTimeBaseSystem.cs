using Leopotam.EcsLite;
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

            _filter = world.Filter<Fog>().Inc<Cooldown>().Inc<FogGrowthData>().End();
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
            }
        }

        protected abstract float GetTimePassed();
    }
}