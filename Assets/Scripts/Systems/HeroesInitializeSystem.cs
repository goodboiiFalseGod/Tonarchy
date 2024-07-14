using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class HeroesInitializeSystem : IEcsInitSystem
    {
        private EcsPool<AvailableHeroes> _heroesPool;
        private EcsPool<InstalledHero> _installedHeroPool;
        private EcsPool<Hexagon> _hexPool;
        private EcsPool<HeroLocationChanged> _availableHeroClickedPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonsPool;
        private EcsFilter _filter;
        private EcsFilter _dirtyHexagonsFilter;
        private EcsFilter _hexFilter;
        
        private EcsWorld _world;

        private IHeroesService _heroesService;
        private IMapService _mapService;
        
        private readonly HeroesWindow _heroesWindow;

        public HeroesInitializeSystem(HeroesWindow heroesWindow, IHeroesService heroesService, IMapService mapService)
        {
            _heroesWindow = heroesWindow;
            _heroesService = heroesService;
            _mapService = mapService;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _heroesPool = _world.GetPool<AvailableHeroes>();
            _installedHeroPool = _world.GetPool<InstalledHero>();
            _availableHeroClickedPool = _world.GetPool<HeroLocationChanged>();
            _hexPool = _world.GetPool<Hexagon>();

            _filter = _world.Filter<AvailableHeroes>().End();
            _hexFilter = _world.Filter<Hexagon>().Inc<Selected>().End();
            _dirtyHexagonsFilter = _world.Filter<DirtyHexagonsComponent>().End();
            _dirtyHexagonsPool = _world.GetPool<DirtyHexagonsComponent>();
            
            _heroesWindow.gameObject.SetActive(false);
            
            InitHeroes(_heroesService.Heroes);
        }

        private void InitHeroes(List<HeroDTO> heroesList)
        {
            int entity = _world.NewEntity();
            ref AvailableHeroes heroesComponent = ref _heroesPool.Add(entity);
            heroesComponent.Value = heroesList.FindAll(hero => hero.HexagonId == null);
            _heroesWindow.UpdateHeroesContent(heroesComponent.Value);

            List<HeroDTO> installedHeroes = heroesList.FindAll(hero => hero.HexagonId != null);

            foreach (var hero in installedHeroes)
            {
                string hexId = hero.HexagonId;
                
                foreach(int hexEntity in _hexFilter)
                {
                    ref Hexagon hex = ref _hexPool.Get(hexEntity);
                    
                    if (hex.Id == hexId)
                    {
                        ref InstalledHero installedHero = ref _installedHeroPool.Add(hexEntity);
                        installedHero.Hero = hero;
                        installedHero.ActiveTime = 0;
                    }
                }
            }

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

                foreach(int hexEntity in _hexFilter)
                {
                    if(!_installedHeroPool.Has(hexEntity))
                    {
                        ref InstalledHero installedHero = ref _installedHeroPool.Add(hexEntity);
                        installedHero.Hero = hero;
                        installedHero.ActiveTime = 0;
                        heroes.Value.Remove(hero);
                        ref Hexagon hexagon = ref _hexPool.Get(hexEntity);
                        foreach (int dirtyHexagonEntity in _dirtyHexagonsFilter)
                        {
                            ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexagonsPool.Get(dirtyHexagonEntity);
                            dirtyHexagonsComponent.IsDirty = true;
                            HexagonDTO hexDTO = _mapService.FindHex(hexagon.Id);
                            hexDTO.Chip = installedHero.Hero.Id;
                            dirtyHexagonsComponent.UpdatedHexagons[hexagon.Id] = hexDTO;
                        }
                        HeroDTO heroDto = _heroesService.FindHero(installedHero.Hero.Id);
                        heroDto.HexagonId = hexagon.Id;
                        _heroesService.Update(heroDto);
                    }
                }

                _heroesWindow.UpdateHeroesContent(heroes.Value);
            }
        }
    }
}
