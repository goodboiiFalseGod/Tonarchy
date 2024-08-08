using System;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class IncreaseFyreSystem : IEcsInitSystem, IEcsRunSystem
    {
        private FyreCurrencyView _fyreCurrencyView;
        private readonly IncomesSettings _incomesSettings;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;
        private EcsFilter _fyreCurrencyFilter;
        private EcsPool<AOIncome> _aoIncomePool;
        private EcsPool<SavableEntity> _saveableEntityPool;
        private EcsFilter _aoIncomeFilter;
        
        public IncreaseFyreSystem(FyreCurrencyView fyreCurrencyView, IncomesSettings incomesSettings)
        {
            _fyreCurrencyView = fyreCurrencyView;
            _incomesSettings = incomesSettings;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fyreCurrencyPool = world.GetPool<FyreCurrency>();
            _aoIncomePool = world.GetPool<AOIncome>();
            _aoIncomeFilter = world.Filter<AOIncome>().End();
            _saveableEntityPool = world.GetPool<SavableEntity>();
            _fyreCurrencyFilter = world.Filter<FyreCurrency>().End();

            //Create new
            if (_fyreCurrencyFilter.GetEntitiesCount() <= 0)
            {
                int fyreEntity = world.NewEntity();
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Add(fyreEntity);
                _saveableEntityPool.Add(fyreEntity);
                fyreCurrency.NextIncomeTime = DateTime.Now.AddSeconds(_incomesSettings.FyreIncomeTime);
                fyreCurrency.Currency = 0;
            }
            //Load from save
            else
            {
                foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
                {
                    ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                    _saveableEntityPool.Add(fyreCurrencyEntity);
                    fyreCurrency.Currency += (int)CalculateIncome(ref fyreCurrency.NextIncomeTime, CalculateMapIncome(), _incomesSettings.FyreIncomeTime);
                }
            }
        }
        
        public void Run(IEcsSystems systems)
        {
            foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);

                fyreCurrency.Currency += (int)CalculateIncome(ref fyreCurrency.NextIncomeTime, CalculateMapIncome(), _incomesSettings.FyreIncomeTime);
                _fyreCurrencyView.SetCurrency(fyreCurrency.Currency);
            }
        }

        private float CalculateIncome(ref DateTime fromTime, float income, float timeToEarn)
        {
            float result = 0;
            
            while (fromTime < DateTime.Now)
            {
                result += income;
                fromTime = fromTime.AddSeconds(timeToEarn);
            }

            return result;
        }

        private float CalculateMapIncome()
        {
            float income = 0;
            
            foreach (int aoIncomeEntity in _aoIncomeFilter)
            {
                ref AOIncome aoIncome = ref _aoIncomePool.Get(aoIncomeEntity);
                
                income += aoIncome.IncomeValue;
            }

            return income;
        }
    }
}