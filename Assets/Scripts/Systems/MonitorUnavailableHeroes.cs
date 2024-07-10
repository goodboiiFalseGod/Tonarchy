using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class MonitorUnavailableHeroes : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<AvailableHeroes> _availableHeroesPool;
        private EcsPool<UnavailableHero> _unavailableHeroPool;
        private EcsPool<HeroLocationChanged> _heroLocationChangedPool;
        
        private EcsFilter _unavailableHeroFilter;
        private EcsFilter _availableHeroesFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _availableHeroesPool = world.GetPool<AvailableHeroes>();
            _unavailableHeroPool = world.GetPool<UnavailableHero>();
            _heroLocationChangedPool = world.GetPool<HeroLocationChanged>();
            
            _unavailableHeroFilter = world.Filter<UnavailableHero>().End();
            _availableHeroesFilter = world.Filter<AvailableHeroes>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int unavailableHeroEntity in _unavailableHeroFilter)
            {
                ref UnavailableHero unavailableHero = ref _unavailableHeroPool.Get(unavailableHeroEntity);

                unavailableHero.UnavailableTime += Time.deltaTime;
                
                if (unavailableHero.UnavailableTime < 60 * 60)
                {
                    continue;
                }

                foreach (int availableHeroEntity in _availableHeroesFilter)
                {
                    ref AvailableHeroes availableHeroes = ref _availableHeroesPool.Get(availableHeroEntity);

                    availableHeroes.Value.Add(unavailableHero.Hero);
                    _unavailableHeroPool.Del(unavailableHeroEntity);
                    
                    int heroLocationChangedEntity = systems.GetWorld().NewEntity();
                    _heroLocationChangedPool.Add(heroLocationChangedEntity);
                }
            }
        }
    }
}