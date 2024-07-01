using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationGrowthSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly PopGrowthCongif _populationConfig;
        private EcsFilter _filter;
        private EcsPool<Health> _healthPool;
        private EcsPool<Population> _populationPool;

        public PopulationGrowthSystem(PopGrowthCongif populationConfig)
        {
            _populationConfig = populationConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _healthPool = world.GetPool<Health>();
            _populationPool = world.GetPool<Population>();

            _filter = world.Filter<Population>().Inc<Health>().Inc<Hexagon>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Health health = ref _healthPool.Get(entity);
                ref Population population = ref _populationPool.Get(entity);

                if (health.Current == health.Max && population.Current <= 0)
                {
                    _populationPool.Del(entity);
                    continue;
                }

                if (!CheckAvailability(entity))
                {
                    population.TimeFromLastTick += Time.deltaTime;
                    continue;
                }

                float fogPercent = health.Current / health.Max;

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
        }

        private bool CheckAvailability(int entity)
        {
            ref Population population = ref _populationPool.Get(entity);

            return !(population.TimeFromLastTick < _populationConfig.BaseGrowthPerTick);
        }
    }
}
