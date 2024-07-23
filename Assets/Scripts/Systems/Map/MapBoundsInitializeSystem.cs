using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class MapBoundsInitializeSystem : IEcsInitSystem
    {
        private MapConfig _mapConfig;
        private EcsFilter _hexagonFilter;
        private EcsPool<MapBounds> _mapBoundsPool;
        private EcsPool<Hexagon> _hexagonPool;

        public MapBoundsInitializeSystem(
            MapConfig mapConfig
            )
        {
            _mapConfig = mapConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _mapBoundsPool = world.GetPool<MapBounds>();
            _hexagonPool = world.GetPool<Hexagon>();

            _hexagonFilter = world.Filter<Hexagon>().End();

            int entity = world.NewEntity();
            ref var mapBounds = ref _mapBoundsPool.Add(entity);
            
            mapBounds.minX = float.MinValue;
            mapBounds.maxX = float.MaxValue;
            mapBounds.minY = float.MinValue;
            mapBounds.maxY = float.MaxValue;
            
            /*mapBounds.minX = float.MaxValue;
            mapBounds.maxX = float.MinValue;
            mapBounds.minY = float.MaxValue;
            mapBounds.maxY = float.MinValue;

            foreach(var hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(hexagonEntity);

                if (hex.Position.y * _mapConfig.OffsetY < mapBounds.minY)
                {
                    mapBounds.minY = hex.Position.y * _mapConfig.OffsetY;
                }

                if(hex.Position.y * _mapConfig.OffsetY > mapBounds.maxY)
                {
                    mapBounds.maxY = hex.Position.y * _mapConfig.OffsetY;
                }

                if(hex.Position.x * _mapConfig.OffsetX < mapBounds.minX)
                {
                    mapBounds.minX  = hex.Position.x * _mapConfig.OffsetX;
                }

                if(hex.Position.x * _mapConfig.OffsetX > mapBounds.maxX)
                {
                    mapBounds.maxX = hex.Position.x * _mapConfig.OffsetX;
                }
            }*/
        }
    }
}