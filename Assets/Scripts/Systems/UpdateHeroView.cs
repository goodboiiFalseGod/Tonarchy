using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateHeroView : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsFilter _hexWithHeroFilter;
        private EcsPool<Hexagon> _hexPool;
        private EcsPool<InstalledHero> _installedHeroPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexPool = world.GetPool<Hexagon>();
            _installedHeroPool = world.GetPool<InstalledHero>();
            
            _filter = world.Filter<Hexagon>().End();
            _hexWithHeroFilter = world.Filter<Hexagon>().Inc<InstalledHero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(var hexEntity in _filter)
            {
                ref Hexagon hex = ref _hexPool.Get(hexEntity);
                hex.View.ToggleHeroView(false);
            }

            foreach (int hexWithHeroEntity in _hexWithHeroFilter)
            {
                ref Hexagon hex = ref _hexPool.Get(hexWithHeroEntity);
                hex.View.ToggleHeroView(true);
            }
        }
    }
}
