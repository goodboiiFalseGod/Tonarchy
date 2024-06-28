using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopCountDisplaySystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Pop> _popsPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _popsPool = world.GetPool<Pop>();

            _filter = world.Filter<Pop>().Inc<Hexagon>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref Pop pop = ref _popsPool.Get(entity);

                hex.View.PopCountView.SetValue(pop.Current, pop.Current > 0);
            }
        }
    }
}
