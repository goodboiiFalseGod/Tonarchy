using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FogIncomeDisplay : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Fog> _fogPool;

        private IncomeWindow _incomeWindow;

        public FogIncomeDisplay(IncomeWindow incomeWindow)
        {
            _incomeWindow = incomeWindow;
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
                ref Fog fog = ref _fogPool.Get(entity);

                _incomeWindow.FogIncomeView.SetValue(fog.Current, fog.Max);
            }
        }
    }
}
