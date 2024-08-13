using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class IncreaseFyreSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IncomesSettings _incomesSettings;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;
        private EcsFilter _fyreCurrencyFilter;
        private EcsPool<HexagonIncome> _aoIncomePool;
        private EcsFilter _aoIncomeFilter;
        
        public IncreaseFyreSystem(IncomesSettings incomesSettings)
        {
            _incomesSettings = incomesSettings;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fyreCurrencyPool = world.GetPool<FyreCurrency>();
            _aoIncomePool = world.GetPool<HexagonIncome>();
            _fyreCurrencyFilter = world.Filter<FyreCurrency>().Inc<HexagonIncome>().End();
            
            foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(fyreCurrencyEntity);
                fyreCurrency.Currency += (int)CalculateIncome(ref fyreCurrency.NextIncomeTime, hexagonIncome.IncomeValue, _incomesSettings.FyreIncomeTime);
            }
        }
        
        public void Run(IEcsSystems systems)
        {
            foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(fyreCurrencyEntity);
                fyreCurrency.Currency += (int)CalculateIncome(ref fyreCurrency.NextIncomeTime, hexagonIncome.IncomeValue, _incomesSettings.FyreIncomeTime);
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
        
    }
}