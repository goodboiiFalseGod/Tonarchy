using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class PopInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly PopGrowthCongif _popGrowthCongif;
        private EcsFilter _filter;
        private EcsPool<Health> _healthPool;
        private EcsPool<Pop> _popsPool;

        public PopInitializeSystem(PopGrowthCongif popGrowthCongif)
        {
            _popGrowthCongif = popGrowthCongif;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _healthPool = world.GetPool<Health>();
            _popsPool = world.GetPool<Pop>();

            _filter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Health>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Health health = ref _healthPool.Get(entity);

                if (health.Current > 0 || _popsPool.Has(entity)) continue;

                ref Pop pops = ref _popsPool.Add(entity);

                pops.Current = 0;
                pops.Max = _popGrowthCongif.MaxPopCount;
                pops.ProgressToNewPop = _popGrowthCongif.BaseGrowthPerTick;
                pops.TimeFromLastTick = 0;
            }
        }
    }
}
