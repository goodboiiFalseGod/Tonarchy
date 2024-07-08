using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationIncomeDisplay : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Population> _populationsPool;

        private HexagonDataUIView _dataUIView;

        public PopulationIncomeDisplay(HexagonDataUIView hexagonDataUIView)
        {
            _dataUIView = hexagonDataUIView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _populationsPool = world.GetPool<Population>();

            _filter = world.Filter<Hexagon>().Inc<Focused>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);

                if (!_populationsPool.Has(entity))
                {
                    _dataUIView.IncomeWindow.PopulationIncomeView.SetValue(0, 0);
                    continue;
                }
                
                ref Population population = ref _populationsPool.Get(entity);

                _dataUIView.IncomeWindow.PopulationIncomeView.SetValue(population.Current, population.Max + population.Enlightment);
            }
        }
    }
}
