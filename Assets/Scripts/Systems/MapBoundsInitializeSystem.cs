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

                if (hex.Position.y * 1.65f < mapBounds.minY)
                    mapBounds.minY = hex.Position.y * 1.65f;
                if(hex.Position.y * 1.65f > mapBounds.maxY)
                    mapBounds.maxY = hex.Position.y * 1.65f;
                if(hex.Position.x * 0.9f < mapBounds.minX)
                    mapBounds.minX  = hex.Position.x * 0.9f;
                if(hex.Position.x * 0.9f > mapBounds.maxX)
                    mapBounds.maxX = hex.Position.x * 0.9f;
            }

            Debug.Log($"mapBounds.minX: {mapBounds.minX}");
            Debug.Log($"mapBounds.maxX: {mapBounds.maxX}");
            Debug.Log($"mapBounds.minY: {mapBounds.minY}");
            Debug.Log($"mapBounds.maxY: {mapBounds.maxY}");
        }
    }
}