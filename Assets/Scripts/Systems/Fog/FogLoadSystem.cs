using Leopotam.EcsLite;
using System;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FogLoadSystem : IEcsInitSystem
    {
        private readonly FogGrowthConfig _fogGrowthConfig;
        private EcsFilter _filter;
        private EcsPool<Health> _healthPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<AverageHealth> _averageHealthPool;

        public FogLoadSystem(FogGrowthConfig fogGrowthConfig)
        {
            _fogGrowthConfig = fogGrowthConfig;
        }

        public void Init(IEcsSystems systems)
        {
            if (!PlayerPrefs.HasKey("LastEnter")) return;

            EcsWorld world = systems.GetWorld();
            _healthPool = world.GetPool<Health>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _averageHealthPool = world.GetPool<AverageHealth>();

            _filter = world.Filter<Health>().Inc<Cooldown>().Inc<FogGrowthData>().End();

            long lastTime = long.Parse(PlayerPrefs.GetString("LastEnter"));
            float timePassed = (float)TimeSpan.FromTicks(DateTime.Now.Ticks - lastTime).TotalSeconds;

            foreach(int entity in _filter)
            {
                ref Health health = ref _healthPool.Get(entity);
                ref AverageHealth averageHealth = ref _averageHealthPool.Add(entity);

                if (health.Current >= health.Max)
                {
                    averageHealth.Value = health.Max;
                    continue;
                }

                ref Cooldown cooldown = ref _cooldownPool.Get(entity);

                float buff = timePassed - (cooldown.Max - cooldown.Current);

                if(buff < 0)
                {
                    cooldown.Current = cooldown.Current + timePassed;
                    continue;
                }

                float growthTickRemains = buff;
                float healthSum = 0;

                for(int i = 0; i < (buff / _fogGrowthConfig.GrowthTickTime); i++)
                {
                    growthTickRemains -= _fogGrowthConfig.GrowthTickTime;

                    if (health.Current >= health.Max)
                    {
                        continue;
                    }

                    health.Current += _fogGrowthConfig.GrowthPerTick;
                    healthSum += health.Current;
                }

                ref FogGrowthData growthData = ref _fogGrowthDataPool.Get(entity);
                growthData.TimeFromLastTick = growthTickRemains;
                averageHealth.Value = healthSum / (buff / _fogGrowthConfig.GrowthTickTime);
            }
        }
    }
}
