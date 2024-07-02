using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraCentralizeSystem : IEcsInitSystem
    {
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<MapBounds> _mapBoundsPool;
        private EcsFilter _cameraFilter;
        private EcsFilter _mapBoundsFilter;
        private readonly MapConfig _mapConfig;

        public CameraCentralizeSystem(
    MapConfig mapConfig
    )
        {
            _mapConfig = mapConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cameraPool = world.GetPool<CameraComponent>();
            _mapBoundsPool = world.GetPool<MapBounds>();

            _cameraFilter = world.Filter<CameraComponent>().End();
            _mapBoundsFilter = world.Filter<MapBounds>().End();

            foreach(int mapBoundsEntity in _mapBoundsFilter)
            {
                ref MapBounds mapBounds = ref _mapBoundsPool.Get(mapBoundsEntity);

                foreach(int cameraEntity in _cameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    UnityEngine.Vector2 min = new UnityEngine.Vector2(mapBounds.minX, mapBounds.minY);
                    UnityEngine.Vector2 max = new UnityEngine.Vector2(mapBounds.maxX, mapBounds.maxY);

                    UnityEngine.Vector2 center = UnityEngine.Vector2.Lerp(min, max, 0.5f);
                    UnityEngine.Vector3 result = new UnityEngine.Vector3(center.x, center.y, camera.CameraView.transform.localPosition.z);

                    camera.CameraView.transform.localPosition = result;
                }
            }
        }
    }
}