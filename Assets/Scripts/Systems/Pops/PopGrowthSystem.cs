using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopGrowthSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly PopGrowthCongif _popConfig;
        private EcsFilter _filter;
        private EcsPool<Health> _healthPool;
        private EcsPool<Pop> _popsPool;

        public PopGrowthSystem(PopGrowthCongif popConfig)
        {
            _popConfig = popConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _healthPool = world.GetPool<Health>();
            _popsPool = world.GetPool<Pop>();

            _filter = world.Filter<Pop>().Inc<Health>().Inc<Hexagon>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Health health = ref _healthPool.Get(entity);
                ref Pop pop = ref _popsPool.Get(entity);

                if (!CheckAvailability(entity))
                {
                    pop.TimeFromLastTick += Time.deltaTime;
                    continue;
                }

                float fogPercent = health.Current / health.Max;

                pop.ProgressToNewPop += _popConfig.BaseGrowthPerTick - _popConfig.BaseGrowthPerTick * fogPercent * 2;
                pop.TimeFromLastTick = 0;

                if(pop.ProgressToNewPop >= 1)
                {
                    pop.Current = Mathf.Clamp(pop.Current + 1, 0, pop.Max);
                    Debug.Log(pop.Current);
                    pop.ProgressToNewPop = 0;
                }
                else if(pop.ProgressToNewPop <= -1)
                {
                    pop.Current = Mathf.Clamp(pop.Current - 1, 0, pop.Max);
                    Debug.Log(pop.Current);
                    pop.ProgressToNewPop = 0;
                }

                if(health.Current == health.Max && pop.Current <= 0)
                {
                    _popsPool.Del(entity);
                }
            }
        }

        private bool CheckAvailability(int entity)
        {
            ref Pop pop = ref _popsPool.Get(entity);

            if (pop.TimeFromLastTick < _popConfig.BaseGrowthPerTick) return false;

            return true;
        }
    }
}
