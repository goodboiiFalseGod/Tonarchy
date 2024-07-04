using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FogIncomeDisplay : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Fog> _fogPool;

        private HexagonDataUIView _dataUIView;

        public FogIncomeDisplay(HexagonDataUIView hexagonDataUIView)
        {
            _dataUIView = hexagonDataUIView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _fogPool = world.GetPool<Fog>();

            _filter = world.Filter<Fog>().Inc<Hexagon>().Inc<Focused>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref Fog population = ref _fogPool.Get(entity);

                _dataUIView.IncomeWindow.FogIncomeView.SetValue(population.Current, population.Max);
            }
        }
    }
}
