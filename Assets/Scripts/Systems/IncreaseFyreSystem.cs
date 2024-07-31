using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class IncreaseFyreSystem : IEcsInitSystem, IEcsRunSystem
    {
        private FyreCurrencyView _fyreCurrencyView;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;
        private EcsFilter _fyreCurrencyFilter;
        private EcsPool<AOIncome> _aoIncomePool;
        private EcsFilter _aoIncomeFilter;

        private int _secordsToEarn = 60;
        private DateTime _nextIncome;
        
        public IncreaseFyreSystem(FyreCurrencyView fyreCurrencyView)
        {
            _fyreCurrencyView = fyreCurrencyView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fyreCurrencyPool = world.GetPool<FyreCurrency>();
            _aoIncomePool = world.GetPool<AOIncome>();
            _aoIncomeFilter = world.Filter<AOIncome>().End();

            int fyreEntity = world.NewEntity();
            ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Add(fyreEntity);
            
            fyreCurrency.Value = (int)CalculateIncomeFromLastEnter(DateTime.Now, CalculateMapIncome());

            _nextIncome = DateTime.Now.AddSeconds(_secordsToEarn);
            
            _fyreCurrencyFilter = world.Filter<FyreCurrency>().End();
        }
        
        public void Run(IEcsSystems systems)
        {
            if (DateTime.Now > _nextIncome)
            {
                while (DateTime.Now > _nextIncome)
                {
                    foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
                    {
                        ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);

                        fyreCurrency.Value += (int)CalculateMapIncome();
                        _fyreCurrencyView.SetCurrency(fyreCurrency.Value);
                    }

                    _nextIncome.AddSeconds(_secordsToEarn);
                }
            }
        }

        private float CalculateIncomeFromLastEnter(DateTime lastEnterDate, float income)
        {
            int difference = DateTime.Now.Second - lastEnterDate.Second;
            float result = 0;
            
            while (difference > _secordsToEarn)
            {
                result += income;
                difference -= _secordsToEarn;
            }

            return result;
        }

        private float CalculateMapIncome()
        {
            float income = 0;
            
            foreach (int aoIncomeEntity in _aoIncomeFilter)
            {
                ref AOIncome aoIncome = ref _aoIncomePool.Get(aoIncomeEntity);
                
                income += aoIncome.Value;
            }

            return income;
        }
    }
}