using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class AOIncomeFromSubjectsSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _hexFilter;
        private EcsFilter _limitsLevelTableFilter;
        private EcsFilter _subjectsIncomeTableFilter;
        private EcsFilter _aoCoefficientTableFilter;
        private EcsPool<AOIncomeProgress> _aoIncomeProgress;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<AOBalance> _aoBalance;
        private EcsPool<Population> _populationPool;
        private EcsPool<Level> _levelPool;
        private EcsPool<InstalledHero> _heroPool;
        private EcsPool<LastAOIncome> _lastIncomePool;
        private EcsPool<MaxAoBalance> _maxAoBalancePool;

        private readonly IBalanceService _balanceService;

        private EcsPool<DirtyHexagonsComponent> _dirtyHexPool;
        private readonly IMapService _mapService;
        private EcsFilter _dirtyHexFilter;

        public AOIncomeFromSubjectsSystem(IBalanceService balanceService, IMapService mapService)
        {
            _balanceService = balanceService;
            _mapService = mapService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            _aoIncomeProgress = world.GetPool<AOIncomeProgress>();
            _aoBalance = world.GetPool<AOBalance>();
            _populationPool = world.GetPool<Population>();
            _levelPool = world.GetPool<Level>();
            _heroPool = world.GetPool<InstalledHero>();
            _lastIncomePool = world.GetPool<LastAOIncome>();
            _maxAoBalancePool = world.GetPool<MaxAoBalance>();
            _hexagonPool = world.GetPool<Hexagon>();

            _dirtyHexPool = world.GetPool<DirtyHexagonsComponent>();
            _dirtyHexFilter = world.Filter<DirtyHexagonsComponent>().End();

            _hexFilter = world.Filter<Hexagon>()
                .Inc<Population>().Inc<AOIncomeProgress>().Inc<AOBalance>().Inc<Level>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexFilter)
            {
                ref AOIncomeProgress incomeProgress = ref _aoIncomeProgress.Get(hexEntity);
                ref AOBalance aoBalance = ref _aoBalance.Get(hexEntity);
                ref Population population = ref _populationPool.Get(hexEntity);
                ref MaxAoBalance maxAoBalance = ref _maxAoBalancePool.Get(hexEntity);
                ref Level level = ref _levelPool.Get(hexEntity);

                FindAOLimits(ref maxAoBalance, level.Value, hexEntity);

                incomeProgress.Cooldown += Time.deltaTime;

                if (incomeProgress.Cooldown < 1)
                {
                    continue;
                }

                incomeProgress.Cooldown -= 1;

                float income = FindIncomeValue(ref population, level.Value);
                
                incomeProgress.Progress += income;
                ref LastAOIncome lastIncome = ref _lastIncomePool.Add(hexEntity);
                lastIncome.Value = income;

                while (incomeProgress.Progress > 1)
                {
                    aoBalance.Currency += 1;
                    incomeProgress.Progress -= 1;

                    aoBalance.Currency = Mathf.Clamp(aoBalance.Currency, 0, maxAoBalance.Value);
                    
                    ref Hexagon hexagon = ref _hexagonPool.Get(hexEntity);
                    HexagonDTO hexagonDto = hexagon.HexagonDto;
                    hexagonDto.Income = aoBalance.Currency;

                    foreach (int dirtyHexEntity in _dirtyHexFilter)
                    {
                        ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexPool.Get(dirtyHexEntity);
                        dirtyHexagonsComponent.UpdatedHexagons[hexagonDto.Id] = hexagonDto;
                        dirtyHexagonsComponent.LastChangeTime = 0;
                    }
                }
            }
        }

        private void FindAOLimits(ref MaxAoBalance maxAoBalanceComponent, int level, int hexEntity)
        {
            maxAoBalanceComponent.Value = 0;
            foreach (MaxAoPerHexLvlDTO table in _balanceService.MaxAoPerHexLvl.Where(table => table.HexLevel == level))
            {
                maxAoBalanceComponent.Value = table.MaxAo;

                if (table.HeroLvl <= 0)
                {
                    continue;
                }
                
                if (!_heroPool.Has(hexEntity))
                {
                    continue;
                }

                ref InstalledHero hero = ref _heroPool.Get(hexEntity);

                if (hero.Hero.Resources.Enlightenment < table.HeroLvl)
                {
                    continue;
                }

                maxAoBalanceComponent.Value = table.MaxAo;
            }
        }

        private float FindIncomeValue(ref Population population, int level)
        {
            float income = 0;

            foreach (SubjectsToAoDTO table in _balanceService.SubjectsToAo)
            {
                if (population.Current < table.Subjects)
                {
                    break;
                }

                income = table.AoPerSec;
            }

            income *= _balanceService.AoIncomeCoefficient[level - 1].Coeff;

            return income;
        }
    }
}