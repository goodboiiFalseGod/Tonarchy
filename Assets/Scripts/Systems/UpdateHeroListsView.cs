using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateHeroListsView : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<UnavailableHero> _unavailableHeroPool;
        private EcsPool<AvailableHeroes> _availableHeroesPool;

        private EcsFilter _unavailableHeroFilter;
        private EcsFilter _availableHeroesFilter;
        private EcsFilter _heroLocationChangedFilter;

        private HeroesWindow _heroesWindow;

        public UpdateHeroListsView(HeroesWindow heroesWindow)
        {
            _heroesWindow = heroesWindow;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _unavailableHeroPool = world.GetPool<UnavailableHero>();
            _availableHeroesPool = world.GetPool<AvailableHeroes>();

            _heroLocationChangedFilter = world.Filter<HeroLocationChanged>().End();
            _availableHeroesFilter = world.Filter<AvailableHeroes>().End();
            _unavailableHeroFilter = world.Filter<UnavailableHero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int heroLocationChanged in _heroLocationChangedFilter)
            {
                foreach (int availableHeroesEntity in _availableHeroesFilter)
                {
                    ref AvailableHeroes availableHeroes = ref _availableHeroesPool.Get(availableHeroesEntity);

                    _heroesWindow.UpdateHeroesContent(availableHeroes.Value);
                }

                List<HeroDTO> unavailableHeroes = new List<HeroDTO>();
                
                foreach (int unavailableHeroEntity in _unavailableHeroFilter)
                {
                    ref UnavailableHero availableHeroes = ref _unavailableHeroPool.Get(unavailableHeroEntity);
                    
                    unavailableHeroes.Add(availableHeroes.Hero);
                }

                _heroesWindow.UpdateUnavailableHeroesContent(unavailableHeroes);
            }
        }
    }
}