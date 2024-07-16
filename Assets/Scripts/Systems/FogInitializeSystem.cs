using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class FogInitializeSystem : IEcsInitSystem
    {
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPoolInject<Hexagon> _hexPool;
        private EcsPool<FogChanged> _fogChangedPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexComponent;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _fogChangedPool = world.GetPool<FogChanged>();
            _filter = world.Filter<Hexagon>().End();

            foreach(int hexEntity in _filter)
            {
                ref Hexagon hex = ref _hexPool.Value.Get(hexEntity);
                if (hex.Type == BiomeType.Statue)
                {
                    hex.View.FogView.Disable();
                    continue;
                }
                
                _fogPool.Add(hexEntity);

                ref Fog fog = ref _fogPool.Get(hexEntity);
                fog.Max = int.Parse(hex.HexagonDto.Clicks);
                fog.Current = int.Parse(hex.HexagonDto.RemainingClicks);
                
                hex.HexagonDto.RemainingClicks = fog.Current.ToString();

                _fogChangedPool.Add(hexEntity);
            }
        }
    }
}
