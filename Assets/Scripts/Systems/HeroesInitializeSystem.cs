using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class HeroesInitializeSystem : IEcsInitSystem
    {
        private EcsPool<AvailableHeroes> _heroesPool;
        private EcsPool<InstalledHero> _installedHeroPool;
        private EcsPool<AvailableHeroClicked> _availableHeroClickedPool;
        private HeroesContainer _heroesContainer;
        private HexagonDataUIView _hexagonDataUIView;
        private EcsFilter _filter;
        private EcsFilter _hexFilter;

        public HeroesInitializeSystem(HeroesContainer heroesContainer, HexagonDataUIView hexagonDataUIView)
        {
            _heroesContainer = heroesContainer;
            _hexagonDataUIView = hexagonDataUIView;
        }

        public void Init(IEcsSystems systems)
        {
            //TODO replace after solution
            _heroesContainer = new HeroesContainer();

            EcsWorld world = systems.GetWorld();

            _heroesPool = world.GetPool<AvailableHeroes>();
            _installedHeroPool = world.GetPool<InstalledHero>();
            _availableHeroClickedPool = world.GetPool<AvailableHeroClicked>();

            _filter = world.Filter<AvailableHeroes>().End();
            _hexFilter = world.Filter<Hexagon>().Inc<Selected>().End();

            int entity = world.NewEntity();
            ref AvailableHeroes heroesComponent = ref _heroesPool.Add(entity);
            heroesComponent.Value = _heroesContainer.Heroes;
            _hexagonDataUIView.HeroesWindow.UpdateHeroesContent(heroesComponent.Value);

            _hexagonDataUIView.HeroesWindow.OnHeroClick += (x) => 
            {
                int newEntity = world.NewEntity();
                ref AvailableHeroClicked heroClicked = ref _availableHeroClickedPool.Add(newEntity);
                heroClicked.Hero = x;
                OnHeroClick(x); 
            }; 
        }

        private void OnHeroClick(HeroDTO hero)
        {
            foreach(int heroesEntity in _filter)
            {
                ref AvailableHeroes heroes = ref _heroesPool.Get(heroesEntity);
                //heroes.Value.Remove(hero);

                foreach(int hexEntity in _hexFilter)
                {
                    if(_installedHeroPool.Has(hexEntity))
                    {
                        ref InstalledHero heroYet = ref _installedHeroPool.Get(hexEntity);
                        //heroes.Value.Add(heroYet.Hero);
                        heroYet.Hero = hero;
                        continue;
                    }

                    ref InstalledHero installedHero = ref _installedHeroPool.Add(hexEntity);
                    installedHero.Hero = hero;
                }

                _hexagonDataUIView.HeroesWindow.UpdateHeroesContent(heroes.Value);
            }
        }
    }
}
