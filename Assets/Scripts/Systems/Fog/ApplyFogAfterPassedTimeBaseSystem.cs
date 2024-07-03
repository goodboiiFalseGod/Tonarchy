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

        protected void Foo()
        {
            float timePassed = GetTimePassed();

            foreach (int entity in _filter)
            {
                ref Fog fog = ref _fogPool.Get(entity);
                ref AverageFog averageFog = ref _averageFogPool.Add(entity);
                ref Cooldown cooldown = ref _cooldownPool.Get(entity);
                ref FogGrowthData growthData = ref _fogGrowthDataPool.Get(entity);

                ApplyFogAfterPassedTime(timePassed, _fogGrowthConfig, ref fog, ref cooldown, ref averageFog, ref growthData);
            }
        }

        protected abstract float GetTimePassed();

        private static void ApplyFogAfterPassedTime(float timePassed, FogGrowthConfig fogGrowthConfig, 
            ref Fog fog, ref Cooldown cooldown, ref AverageFog averageFog, ref FogGrowthData growthData)
        {
            if (fog.Current >= fog.Max)
            {
                averageFog.Value = fog.Max;
                return;
            }

            float buff = timePassed - (cooldown.Max - cooldown.Current);

            if (buff < 0)
            {
                cooldown.Current += timePassed;
                return;
            }

            float growthTickRemains = buff;
            float fogSum = 0;

            for (int i = 0; i < buff / fogGrowthConfig.GrowthTickTime; i++)
            {
                growthTickRemains -= fogGrowthConfig.GrowthTickTime;

                fog.Progress += fogGrowthConfig.GrowthPerTick;

                if (fog.Progress >= 1)
                {
                    fog.Current++;
                    fog.Current = Mathf.Clamp(fog.Current, 0, fog.Max);

                    fog.Progress--;
                }

                fogSum += fog.Current;
            }

            growthData.TimeFromLastTick = growthTickRemains;
            averageFog.Value = fogSum / (buff / fogGrowthConfig.GrowthTickTime);
        }
    }
}