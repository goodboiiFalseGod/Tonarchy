using System;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;
using Unity.VisualScripting;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class IncreaseFyreSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IncomesSettings _incomesSettings;
        private readonly FyreIncomePerHourView _fyreIncomePerHourView;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;
        private EcsFilter _fyreCurrencyFilter;
        private EcsPool<HexagonIncome> _aoIncomePool;
        private EcsFilter _aoIncomeFilter;
        private EcsFilter _gridUpdateFilter;
        
        public IncreaseFyreSystem(IncomesSettings incomesSettings, FyreIncomePerHourView fyreIncomePerHourView)
        {
            _incomesSettings = incomesSettings;
            _fyreIncomePerHourView = fyreIncomePerHourView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fyreCurrencyPool = world.GetPool<FyreCurrency>();
            _aoIncomePool = world.GetPool<HexagonIncome>();
            _fyreCurrencyFilter = world.Filter<FyreCurrency>().Inc<HexagonIncome>().End();
            _gridUpdateFilter = world.Filter<GridUpdated>().End();
            
            foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(fyreCurrencyEntity);
                fyreCurrency.Currency += (int)CalculateIncome(ref fyreCurrency.NextIncomeTime, hexagonIncome.IncomeValue, _incomesSettings.FyreIncomeTime);
            }

            CalcylateHourIncome();
        }
        
        public void Run(IEcsSystems systems)
        {
            foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(fyreCurrencyEntity);
                fyreCurrency.Currency += (int)CalculateIncome(ref fyreCurrency.NextIncomeTime, hexagonIncome.IncomeValue, _incomesSettings.FyreIncomeTime);
            }

            if (_gridUpdateFilter.GetEntitiesCount() == 0)
            {
                return;
            }

            CalcylateHourIncome();
        }

        private void CalcylateHourIncome()
        {
            float hourIncome = 0f;
            
            foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(fyreCurrencyEntity);
                DateTime now = DateTime.Now.AddHours(-1f);
                hourIncome += CalculateIncome(ref now, hexagonIncome.IncomeValue, _incomesSettings.FyreIncomeTime);
            }
            
            _fyreIncomePerHourView.SetIncome(hourIncome);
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
        
        private float CalculateHourIncome(ref DateTime fromTime, float income, float timeToEarn)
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