using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Implementation;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class AOIncomeFromSubjectsSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _hexFilter;
        private EcsFilter _limitsLevelTableFilter;
        private EcsFilter _subjectsIncomeTableFilter;
        private EcsFilter _aoCoeffecientTableFilter;
        private EcsPool<AOIncomeProgress> _aoIncomeProgress;
        private EcsPool<AOBalance> _aoBalance;
        private EcsPool<Population> _populationPool;
        private EcsPool<Level> _levelPool;
        private EcsPool<InstalledHero> _heroPool;
        private EcsPool<LastAOIncome> _lastIncomePool;
        private EcsPool<MaxAoBalance> _maxAoBalancePool;

        private IBalanceService _balanceService;

        public AOIncomeFromSubjectsSystem(IBalanceService balanceService)
        {
            _balanceService = balanceService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            _aoIncomeProgress = world.GetPool<AOIncomeProgress>();
            _aoBalance = world.GetPool<AOBalance>();
            _populationPool = world.GetPool<Population>();
            _levelPool = world.GetPool<Level>();
            _lastIncomePool = world.GetPool<LastAOIncome>();
            _maxAoBalancePool = world.GetPool<MaxAoBalance>();

            _hexFilter = world.Filter<Hexagon>().Inc<Population>().Inc<AOIncomeProgress>().Inc<AOBalance>().Inc<Level>().Inc<MaxAoBalance>().End();
        }

        public void Run(IEcsSystems systems)
        {
                       foreach (int hexEntity in _hexFilter)
                       {
                            ref AOIncomeProgress incomeProgress = ref _aoIncomeProgress.Get(hexEntity);
                            ref AOBalance aoBalance = ref _aoBalance.Get(hexEntity);
                            ref Population population = ref _populationPool.Get(hexEntity);
                            ref Level level = ref _levelPool.Get(hexEntity);
                            ref MaxAoBalance maxAoBalance = ref _maxAoBalancePool.Get(hexEntity);
                            
                            maxAoBalance.Value = 0;
                            foreach (var table in _balanceService.MaxAoPerHexLvl)
                            {
                                if (table.HexLevel != level.Value)
                                {
                                    continue;
                                }

                                maxAoBalance.Value = table.MaxAo;

                                if (table.HeroLvl > 0)
                                {
                                    if (!_heroPool.Has(hexEntity))
                                    {
                                        continue;
                                    }

                                    ref InstalledHero hero = ref _heroPool.Get(hexEntity);

                                    if (hero.Hero.Resources.Enlightenment < table.HeroLvl)
                                    {
                                        continue;
                                    }

                                    maxAoBalance.Value = table.MaxAo;
                                }
                            }

                            incomeProgress.Cooldown += Time.deltaTime;
                    
                            if (incomeProgress.Cooldown >= 1)
                            {
                                incomeProgress.Cooldown -= 1;
                            }
                            else
                            {
                                continue;
                            }

                            float income = 0;
                        
                            foreach (SubjectsToAoDTO table in _balanceService.SubjectsToAo)
                            {
                                if (population.Current < table.Subjects)
                                {
                                    break;
                                }

                                income = table.AoPerSec;
                            }

                            income = income * _balanceService.AoIncomeCoefficient[level.Value - 1].Coeff;
                            
                            incomeProgress.Progress += income;
                            ref LastAOIncome lastIncome = ref _lastIncomePool.Add(hexEntity);
                            lastIncome.Value = income;

                            while (incomeProgress.Progress > 1)
                            {
                                aoBalance.Currency += 1;
                                incomeProgress.Progress -= 1;

                                aoBalance.Currency = Mathf.Clamp(aoBalance.Currency, 0, maxAoBalance.Value);
                            }
                       }
        }
    }
}