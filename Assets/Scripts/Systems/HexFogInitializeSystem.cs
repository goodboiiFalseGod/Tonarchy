using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class HexFogInitializeSystem : IEcsInitSystem
    {
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPoolInject<Hexagon> _hexPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();

            _filter = world.Filter<Hexagon>().End();

            foreach(int hexEntity in _filter)
            {
                ref var hex = ref _hexPool.Value.Get(hexEntity);
                if (hex.Type == BiomeType.Statue)
                {
                    hex.View.FogView.Disable();
                    continue;
                }
                
                _fogPool.Add(hexEntity);

                ref Fog fog = ref _fogPool.Get(hexEntity);
                fog.Max = 70;
                fog.Current = fog.Max;
            }
        }
    }
}
