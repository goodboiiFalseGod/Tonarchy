using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class AOIncomeFromSubjectsSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _hexFilter;
        private EcsFilter _subjectsIncomeTableFilter;
        private EcsPool<SubjectsIncomeTable> _subjectsIncomeTablePool;
        private EcsPool<AOIncomeProgress> _aoIncomePRogress;
        private EcsPool<AOBalance> _aoBalance;
        private EcsPool<Population> _populationPool;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _subjectsIncomeTablePool = world.GetPool<SubjectsIncomeTable>();
            _aoIncomePRogress = world.GetPool<AOIncomeProgress>();
            _aoBalance = world.GetPool<AOBalance>();
            _populationPool = world.GetPool<Population>();

            _hexFilter = world.Filter<Hexagon>().Inc<Population>().Inc<AOIncomeProgress>().Inc<AOBalance>().End();
            _subjectsIncomeTableFilter = world.Filter<SubjectsIncomeTable>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _subjectsIncomeTableFilter)
            {
                ref SubjectsIncomeTable incomeTable = ref _subjectsIncomeTablePool.Get(entity);
                
                foreach (int hexEntity in _hexFilter)
                {
                    ref AOIncomeProgress incomeProgress = ref _aoIncomePRogress.Get(hexEntity);
                    ref AOBalance aoBalance = ref _aoBalance.Get(hexEntity);
                    ref Population population = ref _populationPool.Get(hexEntity);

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
                        if (population.Current < table.Subjects) break;

                        income = table.AoPerSec;
                    }

                    incomeProgress.Progress += income;

                    while (incomeProgress.Progress > 1)
                    {
                        aoBalance.Currency += 1;
                        incomeProgress.Progress -= 1;

                        Debug.Log(aoBalance.Currency);
                    }
                }
            }
        }
    }
}