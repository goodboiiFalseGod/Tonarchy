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
        private EcsPool<Health> _healthPool;
        private EcsPool<Population> _populationPool;
        private EcsPool<AverageHealth> _averageHealthPool;

        public PopulationLoadSystem(PopGrowthCongif populationConfig)
        {
            _populationConfig = populationConfig;
        }

        public void Init(IEcsSystems systems)
        {
            if (!PlayerPrefs.HasKey("LastEnter")) return;

            EcsWorld world = systems.GetWorld();
            _healthPool = world.GetPool<Health>();
            _populationPool = world.GetPool<Population>();
            _averageHealthPool = world.GetPool<AverageHealth>();
            _filter = world.Filter<Population>().Inc<Health>().Inc<Hexagon>().Inc<AverageHealth>().End();

            long lastTime = long.Parse(PlayerPrefs.GetString("LastEnter"));
            float timePassed = (float)TimeSpan.FromTicks(DateTime.Now.Ticks - lastTime).TotalSeconds;

            foreach (int entity in _filter)
            {
                float growthTickRemains = timePassed;
                ref Population population = ref _populationPool.Get(entity);
                ref Health health = ref _healthPool.Get(entity);
                ref AverageHealth avgHealth = ref _averageHealthPool.Get(entity);

                for (int i = 0; i < (timePassed / _populationConfig.TickTime); i++)
                {
                    growthTickRemains -= _populationConfig.TickTime;

                    float fogPercent = avgHealth.Value / health.Max;

                    population.ProgressToNewPop += _populationConfig.BaseGrowthPerTick - _populationConfig.BaseGrowthPerTick * fogPercent * 2;
                    population.TimeFromLastTick = 0;

                    switch (population.ProgressToNewPop)
                    {
                        case >= 1:
                            population.Current = Mathf.Clamp(population.Current + 1, 0, population.Max);
                            population.ProgressToNewPop = 0;
                            break;
                        case <= -1:
                            population.Current = Mathf.Clamp(population.Current - 1, 0, population.Max);
                            population.ProgressToNewPop = 0;
                            break;
                    }
                }

                population.TimeFromLastTick = growthTickRemains;
            }
        }
    }
}
