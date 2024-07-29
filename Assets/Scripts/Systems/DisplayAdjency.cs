using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayAdjency : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;
        
        private readonly AOCurrencyView _aoCurrencyView;

        public DisplayAdjency(AOCurrencyView aoCurrencyView)
        {
            _aoCurrencyView = aoCurrencyView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();
        }

        public void Run(IEcsSystems systems)
        {
            float mapIncome = 0;
            
            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                float income =
                    hexagon.AdjacencyCalculator.CalculateAdditionalIncome(systems.GetWorld(), hexagon.Position);
                
                hexagon.View.PopulationCountView.SetValue(income);
                mapIncome += income;
            }

            _aoCurrencyView.SetCurrency(mapIncome);
        }
    }
}