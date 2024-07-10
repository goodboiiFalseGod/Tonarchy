using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class HeroesInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<AvailableHeroes> _heroesPool;
        private EcsPool<InstalledHero> _installedHeroPool;
        private EcsPool<HeroLocationChanged> _availableHeroClickedPool;
        private EcsFilter _filter;
        private EcsFilter _hexFilter;
        private EcsWorld _world;
        private Task<List<HeroDTO>> _getHeroesTask;

        private bool _stop;
        
        private readonly HeroesWindow _heroesWindow;
        private readonly UserRequests _userRequests;
        private readonly HeroesRequests _heroesRequests;

        public HeroesInitializeSystem(HeroesWindow heroesWindow, UserRequests userRequests, HeroesRequests heroesRequests)
        {
            _heroesWindow = heroesWindow;
            _heroesRequests = heroesRequests;
            _userRequests = userRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _heroesPool = _world.GetPool<AvailableHeroes>();
            _installedHeroPool = _world.GetPool<InstalledHero>();
            _availableHeroClickedPool = _world.GetPool<HeroLocationChanged>();

            _filter = _world.Filter<AvailableHeroes>().End();
            _hexFilter = _world.Filter<Hexagon>().Inc<Selected>().End();

            _getHeroesTask = GetHeroesContainer().AsTask();
            
            _heroesWindow.gameObject.SetActive(false);
        }

        public void Run(IEcsSystems systems)
        {
            if (!_getHeroesTask.IsCompleted || _stop)
            {
                return;
            }

            InitHeroes(_getHeroesTask.Result);
            _stop = true;
        }

        private void InitHeroes(List<HeroDTO> heroesList)
        {
            int entity = _world.NewEntity();
            ref AvailableHeroes heroesComponent = ref _heroesPool.Add(entity);
            heroesComponent.Value = heroesList;
            _heroesWindow.UpdateHeroesContent(heroesComponent.Value);

            _heroesWindow.OnHeroClick += (x) => 
            {
                int newEntity = _world.NewEntity();
                ref HeroLocationChanged heroLocationChanged = ref _availableHeroClickedPool.Add(newEntity);
                heroLocationChanged.Hero = x;
                OnHeroClick(x); 
            };
        }

        private void OnHeroClick(HeroDTO hero)
        {
            foreach(int heroesEntity in _filter)
            {
                ref AvailableHeroes heroes = ref _heroesPool.Get(heroesEntity);
                heroes.Value.Remove(hero);

                foreach(int hexEntity in _hexFilter)
                {
                    if(_installedHeroPool.Has(hexEntity))
                    {
                        ref InstalledHero heroYet = ref _installedHeroPool.Get(hexEntity);
                        heroYet.Hero = hero;
                        heroYet.ActiveTime = 0;
                        continue;
                    }

                    ref InstalledHero installedHero = ref _installedHeroPool.Add(hexEntity);
                    installedHero.Hero = hero;
                    installedHero.ActiveTime = 0;
                }

                _heroesWindow.UpdateHeroesContent(heroes.Value);
            }
        }

        private async UniTask<List<HeroDTO>> GetHeroesContainer()
        {
            await _userRequests.GetUserInfo();
            return await _heroesRequests.GetHeroes();
        }
    }
}
