using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly PopGrowthCongif _popGrowthCongif;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Population> _popsPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonsPool;
        private EcsFilter _hexagonFilter;
        private EcsFilter _dirtyHexagonFilter;
        private EcsFilter _filter;

        public PopulationInitializeSystem(PopGrowthCongif popGrowthCongif)
        {
            _popGrowthCongif = popGrowthCongif;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _popsPool = world.GetPool<Population>();
            _hexagonPool = world.GetPool<Hexagon>();
            _dirtyHexagonsPool = world.GetPool<DirtyHexagonsComponent>();

            _filter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Fog>().End();
            _dirtyHexagonFilter = world.Filter<DirtyHexagonsComponent>().End();
            _hexagonFilter = world.Filter<Hexagon>().End();

            foreach (int hexEntity in _hexagonFilter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(hexEntity);

                if (hex.HexagonDto.Population > 0)
                {
                    ref Population population = ref _popsPool.Add(hexEntity);
                    
                    population.Current = hex.HexagonDto.Population;
                    population.Max = _popGrowthCongif.MaxPopCount;
                    population.ProgressToNewPop = _popGrowthCongif.BaseGrowthPerTick;
                    population.TimeFromLastTick = 0;
                    population.Enlightment = 0;
                }
            }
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
                if (fog.Current >= fog.Max && _popsPool.Has(entity))
                {
                    _popsPool.Del(entity);
                    continue;
                }

                ref Population pops = ref _popsPool.Add(entity);

                pops.Current = 1;
                pops.Max = _popGrowthCongif.MaxPopCount;
                pops.ProgressToNewPop = _popGrowthCongif.BaseGrowthPerTick;
                pops.TimeFromLastTick = 0;
                pops.Enlightment = 0;

                ref Hexagon hexagon = ref _hexagonPool.Get(entity);
                
                foreach (int hexEntity in _dirtyHexagonFilter)
                {
                    ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexagonsPool.Get(hexEntity);

                    HexagonDTO hexagonDto = hexagon.HexagonDto;
                    hexagonDto.Population = pops.Current;
                    dirtyHexagonsComponent.UpdatedHexagons[hexagon.Id] = hexagonDto;
                }
            }
        }
    }
}
