using System;
using CW.Common;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;
using Camera = Tonarchy.MiniGame.Components.Camera;

namespace Tonarchy.MiniGame.Systems
{
    public class FingerZoomSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _pinchDataFilter;
        private EcsFilter _cameraFilter;
        private Vector3 _remainingScale;
        
        private const float DAMPING = 1f;

        private EcsPool<Camera> _cameraPool;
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
            _cameraPool = world.GetPool<Camera>();

            _pinchDataFilter = world.Filter<PinchData>().End();
            _cameraFilter = world.Filter<Camera>().Inc<Zoomable>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                foreach (int cameraEntity in _cameraFilter)
                {
                    ref Camera camera = ref _cameraPool.Get(cameraEntity);

                    Vector3 oldScale = camera.CameraView.transform.localPosition;

                    if (Math.Abs(pinchData.pinchScale - 1.0f) > 0.001f)
                    {
                        pinchData.pinchScale = Mathf.Pow(pinchData.pinchScale, 1);

                        camera.CameraView.orthographicSize = Mathf.Clamp(
                            camera.CameraView.orthographicSize * (1 / pinchData.pinchScale),
                            _playerInputConfig.MinCameraOrthographicSize, _playerInputConfig.MaxCameraOrthographicSize);

                        _remainingScale += camera.CameraView.transform.localPosition - oldScale;
                    }

                    float factor = CwHelper.DampenFactor(DAMPING, Time.deltaTime);
                    Vector3 newRemainingScale = Vector3.Lerp(_remainingScale, Vector3.zero, factor);
                    camera.CameraView.transform.localPosition = oldScale + _remainingScale - newRemainingScale;
                    _remainingScale = newRemainingScale;
                }
            }
        }
    }
}