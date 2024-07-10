using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class MonitorHeroVivacitySystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HeroStatsTable> _heroStats;
        private EcsPool<InstalledHero> _installedHeroesPool;
        private EcsPool<AvailableHeroes> _availableHeroesPool;
        private EcsPool<HeroLocationChanged> _heroLocationChangedPool;
        private EcsPool<UnavailableHero> _unavailableHeroPool;

        private EcsFilter _heroStatsFilter;
        private EcsFilter _installedHeroFilter;
        private EcsFilter _unavailableHeroFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _heroStats = world.GetPool<HeroStatsTable>();
            _installedHeroesPool = world.GetPool<InstalledHero>();
            _heroLocationChangedPool = world.GetPool<HeroLocationChanged>();
            _unavailableHeroPool = world.GetPool<UnavailableHero>();

            _heroStatsFilter = world.Filter<HeroStatsTable>().End();
            _installedHeroFilter = world.Filter<Hexagon>().Inc<InstalledHero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int tableEntity in _heroStatsFilter)
            {
                ref HeroStatsTable statsTable = ref _heroStats.Get(tableEntity);

                foreach (int installedHeroEntity in _installedHeroFilter)
                {
                    ref InstalledHero installedHero = ref _installedHeroesPool.Get(installedHeroEntity);

                    installedHero.ActiveTime += Time.deltaTime;

                    if (installedHero.ActiveTime < statsTable.HeroStats[installedHero.Hero.Resources.Vivacity].Vivacity * 60)
                    {
                        continue;
                    }

                    int unavailableHeroEntity = systems.GetWorld().NewEntity();
                    ref UnavailableHero unavailableHero = ref _unavailableHeroPool.Add(unavailableHeroEntity);

                    unavailableHero.Hero = installedHero.Hero;
                    unavailableHero.UnavailableTime = 0;

                    _installedHeroesPool.Del(installedHeroEntity);
                    
                    int heroLocationChangedEntity = systems.GetWorld().NewEntity();
                    ref HeroLocationChanged heroLocationChanged =
                        ref _heroLocationChangedPool.Add(heroLocationChangedEntity);
                }
            }
        }
    }
}