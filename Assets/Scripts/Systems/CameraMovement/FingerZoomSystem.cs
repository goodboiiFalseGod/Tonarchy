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
        private EcsFilter _zommCameraFilter;

        private EcsPool<CameraComponent> _cameraPool;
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
            _cameraPool = world.GetPool<CameraComponent>();

            _pinchDataFilter = world.Filter<PinchData>().End();
            _zommCameraFilter = world.Filter<CameraComponent>().Inc<Zoomable>().Exc<Focused>().End();

            InitZoom(world);
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                foreach (int cameraEntity in _zommCameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);
                    if (!(Math.Abs(pinchData.pinchScale - 1.0f) > 0.001f))
                    {
                        continue;
                    }
                    pinchData.pinchScale = Mathf.Pow(pinchData.pinchScale, 1);

                    UpdateZoom(ref camera, pinchData.pinchScale);
                }
            }
        }

        private void InitZoom(EcsWorld world)
        {
            var initCameraFilter = world.Filter<CameraComponent>().End();

            foreach (int cameraEntity in initCameraFilter)
            {
                ref var camera = ref _cameraPool.Get(cameraEntity);
                UpdateZoom(ref camera, 1f);
            }
        }

        private void UpdateZoom(ref CameraComponent camera, float scale)
        {
            camera.CameraView.orthographicSize = Mathf.Clamp(
                camera.CameraView.orthographicSize * (1 / scale),
                _playerInputConfig.MinCameraOrthographicSize,
                _playerInputConfig.MaxCameraOrthographicSize);
        }
    }
}
