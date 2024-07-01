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
        private EcsPool<Fog> _fogPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<AverageFog> _averageHealthPool;

        public FogLoadSystem(FogGrowthConfig fogGrowthConfig)
        {
            _fogGrowthConfig = fogGrowthConfig;
        }

        public void Init(IEcsSystems systems)
        {
            if (!PlayerPrefs.HasKey("LastEnter")) return;

            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _averageHealthPool = world.GetPool<AverageFog>();

            _filter = world.Filter<Fog>().Inc<Cooldown>().Inc<FogGrowthData>().End();

            long lastTime = long.Parse(PlayerPrefs.GetString("LastEnter"));
            float timePassed = (float)TimeSpan.FromTicks(DateTime.Now.Ticks - lastTime).TotalSeconds;

            foreach(int entity in _filter)
            {
                ref Fog fog = ref _fogPool.Get(entity);
                ref AverageFog averageHealth = ref _averageHealthPool.Add(entity);

                if (fog.Current >= fog.Max)
                {
                    averageHealth.Value = fog.Max;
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
                float fogSum = 0;

                for(int i = 0; i < (buff / _fogGrowthConfig.GrowthTickTime); i++)
                {
                    growthTickRemains -= _fogGrowthConfig.GrowthTickTime;

                    fog.Progress += _fogGrowthConfig.GrowthPerTick;

                    if (fog.Progress >= 1)
                    {
                        fog.Current++;
                        fog.Current = Mathf.Clamp(fog.Current, 0, fog.Max);

                        fog.Progress--;
                    }

                    fogSum += fog.Current;
                }

                ref FogGrowthData growthData = ref _fogGrowthDataPool.Get(entity);
                growthData.TimeFromLastTick = growthTickRemains;
                averageHealth.Value = fogSum / (buff / _fogGrowthConfig.GrowthTickTime);
            }
        }
    }
}
