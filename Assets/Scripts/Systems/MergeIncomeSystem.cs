using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class MergeIncomeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<AOIncome> _aoIncomePool;
        private EcsFilter _newHexagonFilter;
        private EcsFilter _hexagonFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _aoIncomePool = world.GetPool<AOIncome>();

            _newHexagonFilter = world.Filter<Hexagon>().Inc<AOIncome>().Inc<New>().End();
            _hexagonFilter = world.Filter<Hexagon>().Exc<New>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int newHexagonEntity in _newHexagonFilter)
            {
                ref AOIncome newAoIncome = ref _aoIncomePool.Get(newHexagonEntity);
                ref Hexagon newHexagon = ref _hexagonPool.Get(newHexagonEntity);

                float sum = newAoIncome.IncomeValue;
                
                foreach (int hexagonEntity in _hexagonFilter)
                {
                    ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                    if (hexagon.Position == newHexagon.Position)
                    {
                        ref AOIncome aoIncome = ref _aoIncomePool.Get(hexagonEntity);
                        sum += aoIncome.IncomeValue;
                    }
                }

                newHexagon.View.AOIncomeView.SetValue(sum);
                
                foreach (int hexagonEntity in _hexagonFilter)
                {
                    ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                    if (hexagon.Position == newHexagon.Position)
                    {
                        hexagon.View.AOIncomeView.SetValue(sum);
                    }
                }
            }
        }
    }
}