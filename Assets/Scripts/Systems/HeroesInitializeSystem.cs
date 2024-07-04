using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class HeroesInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<AvailableHeroes> _heroesPool;
        private EcsPool<InstalledHero> _installedHeroPool;
        private EcsPool<AvailableHeroClicked> _availableHeroClickedPool;
        private EcsFilter _filter;
        private EcsFilter _hexFilter;
        private EcsWorld _world;
        private Task<HeroesContainer> _getHeroesTask;

        private bool _stop;
        
        private readonly HexagonDataUIView _hexagonDataUIView;
        private readonly UserRequests _userRequests;
        private readonly HeroesRequests _heroesRequests;

        public HeroesInitializeSystem(HexagonDataUIView hexagonDataUIView, UserRequests userRequests, HeroesRequests heroesRequests)
        {
            _hexagonDataUIView = hexagonDataUIView;
            _heroesRequests = heroesRequests;
            _userRequests = userRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _heroesPool = _world.GetPool<AvailableHeroes>();
            _installedHeroPool = _world.GetPool<InstalledHero>();
            _availableHeroClickedPool = _world.GetPool<AvailableHeroClicked>();

            _filter = _world.Filter<AvailableHeroes>().End();
            _hexFilter = _world.Filter<Hexagon>().Inc<Selected>().End();

            _getHeroesTask = GetHeroesContainer().AsTask();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_getHeroesTask.IsCompleted || _stop) return;
            
            InitHeroes(_getHeroesTask.Result);
            _stop = true;
        }

        private void InitHeroes(HeroesContainer heroesContainer)
        {
            int entity = _world.NewEntity();
            ref AvailableHeroes heroesComponent = ref _heroesPool.Add(entity);
            heroesComponent.Value = heroesContainer.Heroes;
            _hexagonDataUIView.HeroesWindow.UpdateHeroesContent(heroesComponent.Value);

            _hexagonDataUIView.HeroesWindow.OnHeroClick += (x) => 
            {
                int newEntity = _world.NewEntity();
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

        private async UniTask<HeroesContainer> GetHeroesContainer()
        {
            await _userRequests.GetUserInfo();
            return new HeroesContainer(await _heroesRequests.GetHeroes());
        }
    }
}
