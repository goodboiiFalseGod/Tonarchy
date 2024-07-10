using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly PopGrowthCongif _popGrowthCongif;
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Population> _popsPool;

        public PopulationInitializeSystem(PopGrowthCongif popGrowthCongif)
        {
            _popGrowthCongif = popGrowthCongif;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _popsPool = world.GetPool<Population>();

            _filter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Fog>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Fog fog = ref _fogPool.Get(entity);

                if (fog.Current > 0 || _popsPool.Has(entity))
                {
                    continue;
                }
                else if (fog.Current >= fog.Max && _popsPool.Has(entity))
                {
                    _popsPool.Del(entity);
                    continue;
                }

                ref Population pops = ref _popsPool.Add(entity);

                pops.Current = 0;
                pops.Max = _popGrowthCongif.MaxPopCount;
                pops.ProgressToNewPop = _popGrowthCongif.BaseGrowthPerTick;
                pops.TimeFromLastTick = 0;
                pops.Enlightment = 0;
            }
        }
    }
}
