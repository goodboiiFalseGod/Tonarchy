using System;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class CollectFyreByClick : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FyreCurrencyView _fyreCurrencyView;
        private readonly IncomesSettings _incomesSettings;
        private EcsPool<SavableEntity> _saveableEntityPool;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;
        private EcsPool<Global> _globalPool;
        private EcsPool<Hexagon> _hexagonPool;

        private EcsFilter _clickedHexagonFilter;
        private EcsFilter _heldHexagonFilter;
        private EcsFilter _fyreCurrencyFilter;
        private EcsFilter _globalFyreCurrencyFilter;
        
        
        public CollectFyreByClick(FyreCurrencyView fyreCurrencyView, IncomesSettings incomesSettings)
        {
            _fyreCurrencyView = fyreCurrencyView;
            _incomesSettings = incomesSettings;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _saveableEntityPool = world.GetPool<SavableEntity>();
            _fyreCurrencyPool = world.GetPool<FyreCurrency>();
            _globalPool = world.GetPool<Global>();
            _hexagonPool = world.GetPool<Hexagon>();

            _clickedHexagonFilter = world.Filter<Clicked>().Inc<Hexagon>().Inc<FyreCurrency>().End();
            _heldHexagonFilter = world.Filter<Held>().Inc<Hexagon>().Inc<FyreCurrency>().End();
            _globalFyreCurrencyFilter = world.Filter<FyreCurrency>().Inc<Global>().End();
            _fyreCurrencyFilter = world.Filter<FyreCurrency>().Inc<Hexagon>().End();

            Load(world);
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int fyreCurrencyEntity in _fyreCurrencyFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                ref Hexagon hexagon = ref _hexagonPool.Get(fyreCurrencyEntity);

                if (fyreCurrency.Currency > _incomesSettings.FyreCollectThreshold)
                {
                    hexagon.View.ToggleCollect(true);
                }
            }
            
            foreach (int hexagonEntity in _clickedHexagonFilter)
            {
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(hexagonEntity);
                
                if (_incomesSettings.FyreCollectThreshold > fyreCurrency.Currency)
                {
                    continue;
                }
                
                Collect(hexagonEntity);
            }

            foreach (int heldHexagon in _heldHexagonFilter)
            {
                Collect(heldHexagon);
            }
        }

        private void Collect(int entity)
        {
            ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(entity);
            ref Hexagon hexagon = ref _hexagonPool.Get(entity);
                
            foreach (int globalFyreCurrencyEntity in _globalFyreCurrencyFilter)
            {
                ref FyreCurrency globalFyreCurrency = ref _fyreCurrencyPool.Get(globalFyreCurrencyEntity);

                globalFyreCurrency.Currency += fyreCurrency.Currency;
                fyreCurrency.Currency = 0;
                _fyreCurrencyView.SetCurrency(globalFyreCurrency.Currency, hexagon.View);
            }
        }

        private void Load(EcsWorld world)
        {
            EcsFilter fyreCurrencyFilter = world.Filter<FyreCurrency>().Exc<Hexagon>().End();

            if (fyreCurrencyFilter.GetEntitiesCount() == 0)
            {
                int newEntity = world.NewEntity();
                _globalPool.Add(newEntity);
                _saveableEntityPool.Add(newEntity);
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Add(newEntity);
                fyreCurrency.Currency = 0;
                fyreCurrency.NextIncomeTime = DateTime.Now;
                _fyreCurrencyView.SetCurrency(fyreCurrency.Currency);
                return;
            }

            foreach (int fyreCurrencyEntity in fyreCurrencyFilter)
            {
                _globalPool.Add(fyreCurrencyEntity);
                _saveableEntityPool.Add(fyreCurrencyEntity);
                ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Get(fyreCurrencyEntity);
                _fyreCurrencyView.SetCurrency(fyreCurrency.Currency);
            }
        }
    }
}