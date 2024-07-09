using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class ApplyHeroStatsSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Population> _populationPool;
        private EcsPool<InstalledHero> _installedHeroPool;
        private EcsPool<HeroStatsTable> _heroStatsPool;
        private EcsPool<Fog> _fogPool;
        private EcsFilter _heroedHexFilter;
        private EcsFilter _emptyHexFilter;
        private EcsFilter _clickedHeroFilter;
        private EcsFilter _heroStatsFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _populationPool = world.GetPool<Population>();
            _installedHeroPool = world.GetPool<InstalledHero>();
            _heroStatsPool = world.GetPool<HeroStatsTable>();
            _fogPool = world.GetPool<Fog>();
            _clickedHeroFilter = world.Filter<AvailableHeroClicked>().End();
            _heroedHexFilter = world.Filter<Hexagon>().Inc<Population>().Inc<InstalledHero>().Inc<Fog>().End();
            _emptyHexFilter = world.Filter<Hexagon>().Inc<Population>().Exc<InstalledHero>().Inc<Fog>().End();
            _heroStatsFilter = world.Filter<HeroStatsTable>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int heroEntity in _clickedHeroFilter)
            {
                foreach (int heroStatsEntity in _heroStatsFilter)
                {
                    ref HeroStatsTable heroStats = ref _heroStatsPool.Get(heroStatsEntity);
                    
                    foreach (int hexEntity in _heroedHexFilter)
                    {
                        ref InstalledHero hero = ref _installedHeroPool.Get(hexEntity);
                        
                        ref Population population = ref _populationPool.Get(hexEntity);
                        //population.Enlightment = heroStats.HeroStats[hero.Hero.Resources.Enlightenment - 1].Enlightenment;
                        population.Enlightment = heroStats.HeroStats[0].Enlightenment;

                        ref Fog fog = ref _fogPool.Get(hexEntity);
                        //fog.Defence = heroStats.HeroStats[hero.Hero.Resources.Defence - 1].Defence;
                        fog.Defence = heroStats.HeroStats[0].Defence;
                    }
                    
                    foreach (int hexEntity in _emptyHexFilter)
                    {
                        ref Population population = ref _populationPool.Get(hexEntity);
                        population.Enlightment = 0;

                        ref Fog fog = ref _fogPool.Get(hexEntity);
                        fog.Defence = 0;
                    }
                }
                
            }
        }
    }
}