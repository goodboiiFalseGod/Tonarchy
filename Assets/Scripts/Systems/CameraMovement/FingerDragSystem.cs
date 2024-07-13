using CW.Common;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FingerDragSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _pinchDataFilter;
        private EcsFilter _cameraFilter;
        private EcsFilter _mapBoundsFilter;
        private EcsPool<Components.CameraComponent> _cameraPool;
        private EcsPool<PinchData> _pinchDataPool;
        private EcsPool<MapBounds> _mapBoundsPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _pinchDataPool = world.GetPool<PinchData>();
            _cameraPool = world.GetPool<Components.CameraComponent>();
            _mapBoundsPool = world.GetPool<MapBounds>();

            _mapBoundsFilter = world.Filter<MapBounds>().End();
            _pinchDataFilter = world.Filter<PinchData>().End();
            _cameraFilter = world.Filter<Components.CameraComponent>().Inc<Movable>().Exc<Focused>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                if (pinchData.Fingers.Count != 2)
                {
                    continue;
                }

                foreach(int mapBoundsEntity in  _mapBoundsFilter)
                {
                    ref MapBounds mapBounds = ref _mapBoundsPool.Get(mapBoundsEntity);
                    
                    foreach (int cameraEntity in _cameraFilter)
                    {
                        ref var camera = ref _cameraPool.Get(cameraEntity);

                        if (pinchData.screenDelta != Vector2.zero)
                        {
                            var screenPoint = camera.CameraView.WorldToScreenPoint(UnityEngine.Camera.main.transform.position);
                            screenPoint -= (Vector3)pinchData.screenDelta;

                            Vector3 newPosition = camera.CameraView.ScreenToWorldPoint(screenPoint);

                            newPosition.x = Mathf.Clamp(newPosition.x, mapBounds.minX, mapBounds.maxX);
                            newPosition.y = Mathf.Clamp(newPosition.y, mapBounds.minY, mapBounds.maxY);

                            camera.CameraView.transform.position = newPosition;
                        }
                    }
                }

            }
        }
    }
}
