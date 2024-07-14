using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class AOIncomeFromSubjectsSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _hexFilter;
        private EcsFilter _limitsLevelTableFilter;
        private EcsFilter _subjectsIncomeTableFilter;
        private EcsFilter _aoCoeffecientTableFilter;
        private EcsPool<SubjectsIncomeTable> _subjectsIncomeTablePool;
        private EcsPool<AOLimitsPerHexLevelTable> _aoLimitsPerHexLevelTablePool;
        private EcsPool<AOIncomeProgress> _aoIncomeProgress;
        private EcsPool<AOBalance> _aoBalance;
        private EcsPool<Population> _populationPool;
        private EcsPool<Level> _levelPool;
        private EcsPool<InstalledHero> _heroPool;
        private EcsPool<AOIncomeCoeffecientTable> _incomeCoefficientTablePool;
        private EcsPool<LastAOIncome> _lastIncomePool;
        private EcsPool<MaxAoBalance> _maxAoBalancePool;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _subjectsIncomeTablePool = world.GetPool<SubjectsIncomeTable>();
            _aoIncomeProgress = world.GetPool<AOIncomeProgress>();
            _aoBalance = world.GetPool<AOBalance>();
            _populationPool = world.GetPool<Population>();
            _aoLimitsPerHexLevelTablePool = world.GetPool<AOLimitsPerHexLevelTable>();
            _levelPool = world.GetPool<Level>();
            _incomeCoefficientTablePool = world.GetPool<AOIncomeCoeffecientTable>();
            _lastIncomePool = world.GetPool<LastAOIncome>();
            _maxAoBalancePool = world.GetPool<MaxAoBalance>();

            _hexFilter = world.Filter<Hexagon>().Inc<Population>().Inc<AOIncomeProgress>().Inc<AOBalance>().Inc<Level>().Inc<MaxAoBalance>().End();
            _subjectsIncomeTableFilter = world.Filter<SubjectsIncomeTable>().End();
            _limitsLevelTableFilter = world.Filter<AOLimitsPerHexLevelTable>().End();
            _aoCoeffecientTableFilter = world.Filter<AOIncomeCoeffecientTable>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int incomeTableEntity in _subjectsIncomeTableFilter)
            {
                ref SubjectsIncomeTable incomeTable = ref _subjectsIncomeTablePool.Get(incomeTableEntity);

                foreach (int incomeCoefficientEntity in _aoCoeffecientTableFilter)
                {
                    ref AOIncomeCoeffecientTable coeffecientTable =
                        ref _incomeCoefficientTablePool.Get(incomeCoefficientEntity);
                    
                    foreach (int limitsTableEntity in _limitsLevelTableFilter)
                    {
                        ref AOLimitsPerHexLevelTable aoLimitsPerHexLevel =
                            ref _aoLimitsPerHexLevelTablePool.Get(limitsTableEntity);
                        
                        foreach (int hexEntity in _hexFilter)
                        {
                            ref AOIncomeProgress incomeProgress = ref _aoIncomeProgress.Get(hexEntity);
                            ref AOBalance aoBalance = ref _aoBalance.Get(hexEntity);
                            ref Population population = ref _populationPool.Get(hexEntity);
                            ref Level level = ref _levelPool.Get(hexEntity);
                            ref MaxAoBalance maxAoBalance = ref _maxAoBalancePool.Get(hexEntity);
                            
                            maxAoBalance.Value = 0;
                            foreach (var table in aoLimitsPerHexLevel.Value)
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
                        
                            foreach (SubjectsToAoDTO table in incomeTable.Value)
                            {
                                if (population.Current < table.Subjects)
                                {
                                    break;
                                }

                                income = table.AoPerSec;
                            }

                            income = income * coeffecientTable.Value[level.Value - 1].Coeff;
                            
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
        }
    }
}