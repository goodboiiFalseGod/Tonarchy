using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateHeroView : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsFilter _heroClickedFilter;
        private EcsPool<Hexagon> _hexPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexPool = world.GetPool<Hexagon>();

            _heroClickedFilter = world.Filter<AvailableHeroClicked>().End();
            _filter = world.Filter<Hexagon>().Inc<InstalledHero>().Inc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(var heroClicked in _heroClickedFilter)
            {                
                foreach (int entity in _filter)
                {
                    ref Hexagon hex = ref _hexPool.Get(entity);
                    hex.View.ToggleHeroView(true);
                }
            }
        }
    }
}
