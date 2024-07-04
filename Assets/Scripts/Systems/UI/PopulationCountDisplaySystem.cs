using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationCountDisplaySystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Population> _populationsPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _populationsPool = world.GetPool<Population>();

            _filter = world.Filter<Population>().Inc<Hexagon>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref Population population = ref _populationsPool.Get(entity);

                hex.View.PopulationCountView.SetValue(population.Current, population.Current > 0);
            }
        }
    }
}
