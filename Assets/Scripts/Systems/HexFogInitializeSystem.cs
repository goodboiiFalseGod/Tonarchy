using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class HexFogInitializeSystem : IEcsInitSystem
    {
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();

            _filter = world.Filter<Hexagon>().End();

            foreach(int hexEntity in _filter)
            {
                _fogPool.Add(hexEntity);

                ref Fog fog = ref _fogPool.Get(hexEntity);
                fog.Max = 70;
                fog.Current = fog.Max;
            }
        }
    }
}
