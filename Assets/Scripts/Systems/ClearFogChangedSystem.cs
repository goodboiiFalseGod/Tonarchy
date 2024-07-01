using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class ClearFogChangedSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<FogChanged> _fogChangedPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogChangedPool = world.GetPool<FogChanged>();

            _filter = world.Filter<FogChanged>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                _fogChangedPool.Del(entity);
            }
        }
    }
}
