using System.Collections.Generic;
using System.Linq;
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
        private EcsFilter _selectedHexFilter;
        private EcsFilter _hexagonFilter;
        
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
            _selectedHexFilter = _world.Filter<Hexagon>().Inc<Selected>().End();
            _dirtyHexagonsFilter = _world.Filter<DirtyHexagonsComponent>().End();
            _dirtyHexagonsPool = _world.GetPool<DirtyHexagonsComponent>();
            _hexagonFilter = _world.Filter<Hexagon>().End();
            
            _heroesWindow.gameObject.SetActive(false);
            
            InitHeroes(_heroesService.Heroes);
        }

        private void InitHeroes(List<HeroDTO> heroesList)
        {
            int entity = _world.NewEntity();
            ref AvailableHeroes heroesComponent = ref _heroesPool.Add(entity);

            List<string> installedHeroesIds = new List<string>();

            foreach (int hexEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexPool.Get(hexEntity);

                if (hexagon.HexagonDto.Chip != null)
                {
                    installedHeroesIds.Add(hexagon.HexagonDto.Chip);
                }
            }
            
            List<HeroDTO> installedHeroes = heroesList.Where(hero => installedHeroesIds.Contains(hero.Id)).ToList();
            List<HeroDTO> availableHeroes = heroesList.Where(hero => !installedHeroesIds.Contains(hero.Id)).ToList();
            heroesComponent.Value = availableHeroes;
            _heroesWindow.UpdateHeroesContent(availableHeroes);
            
            foreach (var hero in installedHeroes)
            {
                foreach(int hexEntity in _hexagonFilter)
                {
                    ref Hexagon hex = ref _hexPool.Get(hexEntity);
                    
                    if (hex.HexagonDto.Chip == hero.Id)
                    {
                        ref InstalledHero installedHero = ref _installedHeroPool.Add(hexEntity);
                        installedHero.Hero = hero;
                        installedHero.ActiveTime = 0;
                        int newEntity = _world.NewEntity();
                        ref HeroLocationChanged heroLocationChanged = ref _availableHeroClickedPool.Add(newEntity);
                        heroLocationChanged.Hero = hero;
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

                foreach(int hexEntity in _selectedHexFilter)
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
                            HexagonDTO hexDTO = hexagon.HexagonDto;
                            hexDTO.Chip = installedHero.Hero.Id;
                            dirtyHexagonsComponent.UpdatedHexagons[hexagon.Id] = hexDTO;
                            dirtyHexagonsComponent.LastChangeTime = 0;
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
