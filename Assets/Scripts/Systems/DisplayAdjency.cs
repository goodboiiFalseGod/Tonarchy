using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayAdjency : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                
                hexagon.View.PopulationCountView.SetValue(hexagon.AdjacencyCalculator.
                    CalculateAdditionalIncome(systems.GetWorld(), hexagon.Position));
            }
        }
    }
}