using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class MonitorHeroVivacitySystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<InstalledHero> _installedHeroesPool;
        private EcsPool<AvailableHeroes> _availableHeroesPool;
        private EcsPool<HeroLocationChanged> _heroLocationChangedPool;
        private EcsPool<UnavailableHero> _unavailableHeroPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonsPool;

        private EcsFilter _heroStatsFilter;
        private EcsFilter _installedHeroFilter;
        private EcsFilter _unavailableHeroFilter;
        private EcsFilter _dirtyHexagonsFilter;

        private IMapService _mapService;
        private IHeroesService _heroesService;

        private IBalanceService _balanceService;

        public MonitorHeroVivacitySystem(IMapService mapService, IHeroesService heroesService, IBalanceService balanceService)
        {
            _mapService = mapService;
            _heroesService = heroesService;
            _balanceService = balanceService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            _installedHeroesPool = world.GetPool<InstalledHero>();
            _heroLocationChangedPool = world.GetPool<HeroLocationChanged>();
            _unavailableHeroPool = world.GetPool<UnavailableHero>();
            _hexagonPool = world.GetPool<Hexagon>();
            _dirtyHexagonsPool = world.GetPool<DirtyHexagonsComponent>();
            
            _installedHeroFilter = world.Filter<Hexagon>().Inc<InstalledHero>().End();
            _dirtyHexagonsFilter = world.Filter<DirtyHexagonsComponent>().End();

            float passedTime;
            
            if (!PlayerPrefs.HasKey("LastEnter"))
            {
                passedTime = 0f;
                return;
            }

            long lastTime = long.Parse(PlayerPrefs.GetString("LastEnter"));
            passedTime =  (float) TimeSpan.FromTicks(DateTime.Now.Ticks - lastTime).TotalSeconds;
            
            foreach (int installedHeroEntity in _installedHeroFilter)
            {
                ref InstalledHero installedHero = ref _installedHeroesPool.Get(installedHeroEntity);
                ref Hexagon hex = ref _hexagonPool.Get(installedHeroEntity);

                if (passedTime < _balanceService.HeroStats[installedHero.Hero.Resources.Vivacity].Vivacity * 60)
                {
                    installedHero.ActiveTime += passedTime;
                    continue;
                }

                int unavailableHeroEntity = systems.GetWorld().NewEntity();
                ref UnavailableHero unavailableHero = ref _unavailableHeroPool.Add(unavailableHeroEntity);

                unavailableHero.Hero = installedHero.Hero;
                unavailableHero.UnavailableTime = passedTime - _balanceService.HeroStats[installedHero.Hero.Resources.Vivacity].Vivacity * 60;
                    
                int heroLocationChangedEntity = systems.GetWorld().NewEntity();
                ref HeroLocationChanged heroLocationChanged =
                    ref _heroLocationChangedPool.Add(heroLocationChangedEntity);

                foreach (int dirtyHexagonEntity in _dirtyHexagonsFilter)
                {
                    ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexagonsPool.Get(dirtyHexagonEntity);
                    HexagonDTO hexDTO = hex.HexagonDto;
                    hexDTO.Chip = null;
                    dirtyHexagonsComponent.UpdatedHexagons[hex.Id] = hexDTO;
                    dirtyHexagonsComponent.LastChangeTime = 0;
                }
                    
                HeroDTO heroDto = _heroesService.FindHero(installedHero.Hero.Id);
                heroDto.HexagonId = null;
                _heroesService.Update(heroDto);
                
                _installedHeroesPool.Del(installedHeroEntity);
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int installedHeroEntity in _installedHeroFilter)
            {
                ref InstalledHero installedHero = ref _installedHeroesPool.Get(installedHeroEntity);
                ref Hexagon hex = ref _hexagonPool.Get(installedHeroEntity);

                installedHero.ActiveTime += Time.deltaTime;

                if (installedHero.ActiveTime < _balanceService.HeroStats[installedHero.Hero.Resources.Vivacity].Vivacity * 60)
                {
                    continue;
                }

                int unavailableHeroEntity = systems.GetWorld().NewEntity();
                ref UnavailableHero unavailableHero = ref _unavailableHeroPool.Add(unavailableHeroEntity);

                unavailableHero.Hero = installedHero.Hero;
                unavailableHero.UnavailableTime = 0;
                    
                int heroLocationChangedEntity = systems.GetWorld().NewEntity();
                ref HeroLocationChanged heroLocationChanged =
                    ref _heroLocationChangedPool.Add(heroLocationChangedEntity);

                foreach (int dirtyHexagonEntity in _dirtyHexagonsFilter)
                {
                    ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexagonsPool.Get(dirtyHexagonEntity);
                    HexagonDTO hexDTO = hex.HexagonDto;
                    hexDTO.Chip = null;
                    dirtyHexagonsComponent.UpdatedHexagons[hex.Id] = hexDTO;
                    dirtyHexagonsComponent.LastChangeTime = 0;
                }
                    
                HeroDTO heroDto = _heroesService.FindHero(installedHero.Hero.Id);
                heroDto.HexagonId = null;
                _heroesService.Update(heroDto);
                
                _installedHeroesPool.Del(installedHeroEntity);
            }
        }
    }
}