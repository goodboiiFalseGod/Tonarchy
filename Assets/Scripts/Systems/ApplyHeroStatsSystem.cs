using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Implementation;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Systems
{
    public class ApplyHeroStatsSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Population> _populationPool;
        private EcsPool<InstalledHero> _installedHeroPool;
        private EcsPool<Fog> _fogPool;
        private EcsFilter _heroedHexFilter;
        private EcsFilter _emptyHexFilter;
        private EcsFilter _clickedHeroFilter;
        private EcsFilter _heroStatsFilter;

        private IBalanceService _balanceService;
        public ApplyHeroStatsSystem(IBalanceService balanceService)
        {
            _balanceService = balanceService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _populationPool = world.GetPool<Population>();
            _installedHeroPool = world.GetPool<InstalledHero>();
            _fogPool = world.GetPool<Fog>();
            _clickedHeroFilter = world.Filter<HeroLocationChanged>().End();
            _heroedHexFilter = world.Filter<Hexagon>().Inc<Population>().Inc<InstalledHero>().Inc<Fog>().End();
            _emptyHexFilter = world.Filter<Hexagon>().Inc<Population>().Exc<InstalledHero>().Inc<Fog>().End();
            
            foreach (int hexEntity in _heroedHexFilter)
            {
                ref InstalledHero hero = ref _installedHeroPool.Get(hexEntity);
                        
                ref Population population = ref _populationPool.Get(hexEntity);
                population.Enlightment = _balanceService.HeroStats[0].Enlightenment;

                ref Fog fog = ref _fogPool.Get(hexEntity);
                fog.Defence = _balanceService.HeroStats[0].Defence;
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int heroEntity in _clickedHeroFilter)
            {
                foreach (int hexEntity in _heroedHexFilter)
                {
                    ref InstalledHero hero = ref _installedHeroPool.Get(hexEntity);
                        
                    ref Population population = ref _populationPool.Get(hexEntity);
                    population.Enlightment = _balanceService.HeroStats[0].Enlightenment;

                    ref Fog fog = ref _fogPool.Get(hexEntity);
                    fog.Defence = _balanceService.HeroStats[0].Defence;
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