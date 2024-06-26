using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class MapBoundsInitializeSystem : IEcsInitSystem
    {
        private EcsFilter _hexagonFilter;
        private EcsPool<MapBounds> _mapBoundsPool;
        private EcsPool<Hexagon> _hexagonPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _mapBoundsPool = world.GetPool<MapBounds>();
            _hexagonPool = world.GetPool<Hexagon>();

            _hexagonFilter = world.Filter<Hexagon>().End();

            int entity = world.NewEntity();
            _mapBoundsPool.Add(entity);

            ref var mapBounds = ref _mapBoundsPool.Get(entity);
            mapBounds.minX = float.MaxValue;
            mapBounds.maxX = float.MinValue;
            mapBounds.minY = float.MaxValue;
            mapBounds.maxY = float.MinValue;

            foreach(var hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(hexagonEntity);

                const float xMultiplier = 0.96f;
                const float yMultiplier = -1.71f;
                
                if (hex.Position.y * yMultiplier < mapBounds.minY)
                    mapBounds.minY = hex.Position.y * yMultiplier;
                if(hex.Position.y * yMultiplier > mapBounds.maxY)
                    mapBounds.maxY = hex.Position.y * yMultiplier;
                if(hex.Position.x * xMultiplier < mapBounds.minX)
                    mapBounds.minX  = hex.Position.x * xMultiplier;
                if(hex.Position.x * xMultiplier > mapBounds.maxX)
                    mapBounds.maxX = hex.Position.x * xMultiplier;
            }

            Debug.Log($"mapBounds.minX: {mapBounds.minX}");
            Debug.Log($"mapBounds.maxX: {mapBounds.maxX}");
            Debug.Log($"mapBounds.minY: {mapBounds.minY}");
            Debug.Log($"mapBounds.maxY: {mapBounds.maxY}");
        }
    }
}