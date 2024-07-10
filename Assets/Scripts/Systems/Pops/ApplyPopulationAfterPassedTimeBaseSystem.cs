using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public abstract class ApplyPopulationAfterPassedTimeBaseSystem : IEcsInitSystem
    {
        private readonly PopGrowthCongif _populationConfig;
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Population> _populationPool;
        private EcsPool<AverageFog> _averageFogPool;

        protected ApplyPopulationAfterPassedTimeBaseSystem(PopGrowthCongif populationConfig)
        {
            _populationConfig = populationConfig;
        }
        
        protected abstract float GetTimePassed();
        public virtual void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _populationPool = world.GetPool<Population>();
            _averageFogPool = world.GetPool<AverageFog>();
            _filter = world.Filter<Population>().Inc<Fog>().Inc<Hexagon>().Inc<AverageFog>().End();
            
            ApplyPopulation();
        }

        protected void ApplyPopulation()
        {
            float timePassed = GetTimePassed();
            if (timePassed == 0)
            {
                return;
            }

            foreach (int entity in _filter)
            {
                float growthTickRemains = timePassed;
                ref Population population = ref _populationPool.Get(entity);
                ref Fog fog = ref _fogPool.Get(entity);
                ref AverageFog averageFog = ref _averageFogPool.Get(entity);

                for (int i = 0; i < timePassed / _populationConfig.TickTime; i++)
                {
                    growthTickRemains -= _populationConfig.TickTime;

                    float fogPercent = averageFog.Value / fog.Max;

                    population.ProgressToNewPop += _populationConfig.BaseGrowthPerTick - _populationConfig.BaseGrowthPerTick * fogPercent * 2;
                    population.TimeFromLastTick = 0;

                    switch (population.ProgressToNewPop)
                    {
                        case >= 1:
                            population.Current = Mathf.Clamp(population.Current + 1, 0, population.Max + population.Enlightment);
                            population.ProgressToNewPop--;
                            break;
                        case <= -1:
                            population.Current = Mathf.Clamp(population.Current - 1, 0, population.Max + population.Enlightment);
                            population.ProgressToNewPop++;
                            break;
                    }
                }

                population.TimeFromLastTick = growthTickRemains;
            }
        }
    }
}