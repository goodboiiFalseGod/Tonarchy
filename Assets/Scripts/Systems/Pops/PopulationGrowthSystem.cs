using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationGrowthSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly PopGrowthCongif _populationConfig;
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Population> _populationPool;
        private EcsPoolInject<PopulationChanged> _populationChangedPool;
        
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonsPool;
        private EcsPool<Level> _levelPool;
        private EcsFilter _dirtyHexagonFilter;
        private IBalanceService _balanceService;

        public PopulationGrowthSystem(PopGrowthCongif populationConfig, IBalanceService balanceService)
        {
            _balanceService = balanceService;
            _populationConfig = populationConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _populationPool = world.GetPool<Population>();
            _hexagonPool = world.GetPool<Hexagon>();
            _dirtyHexagonsPool = world.GetPool<DirtyHexagonsComponent>();
            _levelPool = world.GetPool<Level>();

            _dirtyHexagonFilter = world.Filter<DirtyHexagonsComponent>().End();
            _filter = world.Filter<Population>().Inc<Fog>().Inc<Hexagon>().Inc<Level>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Fog fog = ref _fogPool.Get(entity);
                ref Population population = ref _populationPool.Get(entity);
                ref Level level = ref _levelPool.Get(entity);

                population.Max = _balanceService.MaxSubjectsPerHexLvl[level.Value - 1].MaxSubjects;

                if (fog.Current >= fog.Max)
                {
                    population.Current = 0;
                    SetDirty(entity, ref population);
                    continue;
                }

                if (!CheckAvailability(entity))
                {
                    population.TimeFromLastTick += Time.deltaTime;
                    continue;
                }

                float fogPercent = fog.Current / (float)fog.Max;

                population.ProgressToNewPop += _populationConfig.BaseGrowthPerTick - _populationConfig.BaseGrowthPerTick * fogPercent * 2;
                population.TimeFromLastTick = 0;

                while (population.ProgressToNewPop >= 1 || population.ProgressToNewPop <= -1)
                {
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
                    _populationChangedPool.Value.Add(entity);
                }
                
                SetDirty(entity, ref population);
            }
        }

        private void SetDirty(int entity, ref Population population)
        {
            ref Hexagon hexagon = ref _hexagonPool.Get(entity);
                
            foreach (int hexEntity in _dirtyHexagonFilter)
            {
                ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexagonsPool.Get(hexEntity);

                HexagonDTO hexagonDto = hexagon.HexagonDto;
                hexagonDto.Population = population.Current;
                dirtyHexagonsComponent.UpdatedHexagons[hexagon.Id] = hexagonDto;
            }
        }

        private bool CheckAvailability(int entity)
        {
            ref Population population = ref _populationPool.Get(entity);

            return !(population.TimeFromLastTick < _populationConfig.TickTime);
        }
    }
}
