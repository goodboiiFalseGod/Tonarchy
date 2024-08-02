using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class InitializeAdjency : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<AOIncome> _aoIncomePool;
        private EcsFilter _hexagonFilter;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexagonPool = world.GetPool<Hexagon>();
            _aoIncomePool = world.GetPool<AOIncome>();
            _hexagonFilter = world.Filter<Hexagon>().Inc<New>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                float income =
                    hexagon.AdjacencyCalculator.CalculateAdditionalIncome(systems.GetWorld(), hexagon.Position);

                ref AOIncome aoIncome = ref _aoIncomePool.Add(hexagonEntity);
                aoIncome.Value = income;
                
                hexagon.View.PopulationCountView.SetValue(income);
            }
        }
    }
}