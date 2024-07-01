using Leopotam.EcsLite;
using System;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationLoadSystem : IEcsInitSystem
    {
        private readonly PopGrowthCongif _populationConfig;
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Population> _populationPool;
        private EcsPool<AverageFog> _averageHealthPool;

        public PopulationLoadSystem(PopGrowthCongif populationConfig)
        {
            _populationConfig = populationConfig;
        }

        public void Init(IEcsSystems systems)
        {
            if (!PlayerPrefs.HasKey("LastEnter")) return;

            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _populationPool = world.GetPool<Population>();
            _averageHealthPool = world.GetPool<AverageFog>();
            _filter = world.Filter<Population>().Inc<Fog>().Inc<Hexagon>().Inc<AverageFog>().End();

            long lastTime = long.Parse(PlayerPrefs.GetString("LastEnter"));
            float timePassed = (float)TimeSpan.FromTicks(DateTime.Now.Ticks - lastTime).TotalSeconds;

            foreach (int entity in _filter)
            {
                float growthTickRemains = timePassed;
                ref Population population = ref _populationPool.Get(entity);
                ref Fog fog = ref _fogPool.Get(entity);
                ref AverageFog avgHealth = ref _averageHealthPool.Get(entity);

                for (int i = 0; i < (timePassed / _populationConfig.TickTime); i++)
                {
                    growthTickRemains -= _populationConfig.TickTime;

                    float fogPercent = avgHealth.Value / fog.Max;

                    population.ProgressToNewPop += _populationConfig.BaseGrowthPerTick - _populationConfig.BaseGrowthPerTick * fogPercent * 2;
                    population.TimeFromLastTick = 0;

                    if (population.ProgressToNewPop >= 1)
                    {
                        population.Current = Mathf.Clamp(population.Current + 1, 0, population.Max);
                        population.ProgressToNewPop--;
                    }
                    else if (population.ProgressToNewPop <= -1)
                    {
                        population.Current = Mathf.Clamp(population.Current - 1, 0, population.Max);
                        population.ProgressToNewPop--;
                    }
                }

                population.TimeFromLastTick = growthTickRemains;
            }
        }
    }
}
