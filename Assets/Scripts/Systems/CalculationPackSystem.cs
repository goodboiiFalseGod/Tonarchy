using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Utils;

namespace Tonarchy.MiniGame.Systems
{
    public class CalculationNewPackSystem : IEcsInitSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            CalculatePack(systems);
        }

        private void CalculatePack(IEcsSystems systems)
        {
            var weights = new Dictionary<int, float>(); 

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                var modifier = hexagon.AppearanceCalculator.Calculate(systems.GetWorld());

                var result = (modifier.baseChance * (1 + modifier.multiplierChance) + modifier.flatChance) *
                             (1 + modifier.totalMultiplierChance);
                weights[hexagonEntity] = Math.Clamp(0, float.MaxValue, result);
            }

            if (weights.Count == 0)
            {
                return;
            }
            
            for (int i = 0; i < 5; i++)
            {
                var hexagonEntity = WeightedRandom.Get(weights);
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                var type = hexagon.Type;
            }
        }
    }
}