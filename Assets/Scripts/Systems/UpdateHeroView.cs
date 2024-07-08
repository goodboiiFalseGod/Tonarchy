using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateHeroView : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsFilter _heroClickedFilter;
        private EcsFilter _unselectedHexFilter;
        private EcsPool<Hexagon> _hexPool;
        private EcsPool<AvailableHeroClicked> _availableHeroClickedPool;
        private EcsPool<InstalledHero> _installedHeroPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexPool = world.GetPool<Hexagon>();
            _availableHeroClickedPool = world.GetPool<AvailableHeroClicked>();
            _installedHeroPool = world.GetPool<InstalledHero>();

            _heroClickedFilter = world.Filter<AvailableHeroClicked>().End();
            _filter = world.Filter<Hexagon>().Inc<InstalledHero>().Inc<Selected>().End();
            _unselectedHexFilter = world.Filter<Hexagon>().Inc<InstalledHero>().Exc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(var heroClickedEntity in _heroClickedFilter)
            {
                ref AvailableHeroClicked heroClicked = ref _availableHeroClickedPool.Get(heroClickedEntity);

                foreach (int entity in _filter)
                {
                    ref Hexagon hex = ref _hexPool.Get(entity);
                    hex.View.ToggleHeroView(true);
                }

                foreach(int entity in _unselectedHexFilter)
                {
                    ref InstalledHero installedHero = ref _installedHeroPool.Get(entity);

                    if (heroClicked.Hero != installedHero.Hero) continue;

                    ref Hexagon hex = ref _hexPool.Get(entity);
                    hex.View.ToggleHeroView(false);
                    _installedHeroPool.Del(entity);
                }
            }
        }
    }
}
