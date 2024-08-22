using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class MergeIncomeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<HexagonIncome> _aoIncomePool;
        private EcsFilter _newHexagonFilter;
        private EcsFilter _hexagonFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _aoIncomePool = world.GetPool<HexagonIncome>();

            _newHexagonFilter = world.Filter<Hexagon>().Inc<HexagonIncome>().Inc<New>().End();
            _hexagonFilter = world.Filter<Hexagon>().Inc<HexagonIncome>().Exc<New>().End();
            
            Merge();
        }

        public void Run(IEcsSystems systems)
        {
            if (_newHexagonFilter.GetEntitiesCount() == 0)
            {
                return;
            }
            
            Merge();
        }

        private void Merge()
        {
            // Словарь для хранения сумм доходов для каждой позиции
            Dictionary<Vector2Int, float> positionIncomeMap = new Dictionary<Vector2Int, float>();

            // Сначала суммируем доходы для каждой позиции
            foreach (int newHexagonEntity in _newHexagonFilter)
            {
                ref HexagonIncome newHexagonIncome = ref _aoIncomePool.Get(newHexagonEntity);
                ref Hexagon newHexagon = ref _hexagonPool.Get(newHexagonEntity);

                Vector2Int position = newHexagon.Position;

                if (!positionIncomeMap.ContainsKey(position))
                {
                    positionIncomeMap[position] = 0f;
                }

                positionIncomeMap[position] += newHexagonIncome.IncomeValue;
            }

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                Vector2Int position = hexagon.Position;

                if (!positionIncomeMap.ContainsKey(position))
                {
                    positionIncomeMap[position] = 0f;
                }

                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(hexagonEntity);
                positionIncomeMap[position] += hexagonIncome.IncomeValue;
            }

            // Затем обновляем значения на основе подсчитанных сумм
            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                Vector2Int position = hexagon.Position;

                if (positionIncomeMap.TryGetValue(position, out float totalIncome))
                {
                    hexagon.View.AOIncomeView.SetValue(totalIncome);
                }
            }
        }

    }
}