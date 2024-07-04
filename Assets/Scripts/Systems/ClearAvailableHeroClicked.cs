using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class ClearAvailableHeroClicked : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<AvailableHeroClicked> _clickedPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _clickedPool = world.GetPool<AvailableHeroClicked>();

            _filter = world.Filter<AvailableHeroClicked>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                _clickedPool.Del(entity);
            }
        }
    }
}
