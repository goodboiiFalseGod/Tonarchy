using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FingerZoomSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _pinchDataFilter;
        private EcsFilter _cameraFilter;

        private EcsPool<Components.CameraComponent> _cameraPool;
        private EcsPool<PinchData> _pinchDataPool;
        
        private readonly PlayerInputConfig _playerInputConfig;

        public FingerZoomSystem(PlayerInputConfig playerInputConfig)
        {
            _playerInputConfig = playerInputConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _pinchDataPool = world.GetPool<PinchData>();
            _cameraPool = world.GetPool<Components.CameraComponent>();

            _pinchDataFilter = world.Filter<PinchData>().End();
            _cameraFilter = world.Filter<Components.CameraComponent>().Inc<Zoomable>().Exc<Focused>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                foreach (int cameraEntity in _cameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    Vector3 oldScale = camera.CameraView.transform.localPosition;

                    if (!(Math.Abs(pinchData.pinchScale - 1.0f) > 0.001f))
                    {
                        continue;
                    }

                    pinchData.pinchScale = Mathf.Pow(pinchData.pinchScale, 1);

                    camera.CameraView.orthographicSize = Mathf.Clamp(
                        camera.CameraView.orthographicSize * (1 / pinchData.pinchScale),
                        _playerInputConfig.MinCameraOrthographicSize, _playerInputConfig.MaxCameraOrthographicSize);
                }
            }
        }
    }
}
