using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationIncomeDisplay : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Population> _populationsPool;

        private IncomeWindow _incomeWindow;

        public PopulationIncomeDisplay(IncomeWindow incomeWindow)
        {
            _incomeWindow = incomeWindow;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _populationsPool = world.GetPool<Population>();

            _filter = world.Filter<Hexagon>().Inc<Focused>().End();

            _incomeWindow.gameObject.SetActive(false);
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);

                if (!_populationsPool.Has(entity))
                {
                    _incomeWindow.PopulationIncomeView.SetValue(0, 0);
                    continue;
                }
                
                ref Population population = ref _populationsPool.Get(entity);

                _incomeWindow.PopulationIncomeView.SetValue(population.Current, population.Max + population.Enlightment);
            }
        }
    }
}
