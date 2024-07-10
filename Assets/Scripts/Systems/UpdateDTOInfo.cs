using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateDTOInfo : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsFilter _heroClickedFilter;
        private EcsPool<Hexagon> _hexPool;
        private EcsPool<HeroLocationChanged> _availableHeroClickedPool;

        private HeroesRequests _heroesRequests;
        private MapRequests _mapRequests;

        public UpdateDTOInfo(HeroesRequests heroesRequests, MapRequests mapRequests)
        {
            _heroesRequests = heroesRequests;
            _mapRequests = mapRequests;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexPool = world.GetPool<Hexagon>();
            _availableHeroClickedPool = world.GetPool<HeroLocationChanged>();

            _heroClickedFilter = world.Filter<HeroLocationChanged>().End();
            _filter = world.Filter<Hexagon>().Inc<InstalledHero>().Inc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(var heroClicked in _heroClickedFilter)
            {
                ref HeroLocationChanged avaiableHeroLocationChanged = ref _availableHeroClickedPool.Get(heroClicked);
               
                foreach (int entity in _filter)
                {
                    ref Hexagon hex = ref _hexPool.Get(entity);

                    //avaiableHeroClicked.Hero.HexagonId = ???;
                    //hexDTO.HeroId = avaiableHeroClicked.Id;
                }
            }
        }
    }
}
