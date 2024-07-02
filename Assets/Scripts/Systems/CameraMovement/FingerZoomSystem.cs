using CW.Common;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FingerZoomSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _pinchDataFilter;
        private EcsFilter _cameraFilter;

        private EcsPool<Components.CameraComponent> _cameraPool;
        private EcsPool<PinchData> _pinchDataPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _pinchDataPool = world.GetPool<PinchData>();
            _cameraPool = world.GetPool<Components.CameraComponent>();

            _pinchDataFilter = world.Filter<PinchData>().End();
            _cameraFilter = world.Filter<Components.CameraComponent>().Inc<Zoomable>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                foreach (int cameraEntity in _cameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    if (pinchData.pinchScale != 1.0f)
                    {
                        pinchData.pinchScale = Mathf.Pow(pinchData.pinchScale, 1);

                        camera.CameraView.orthographicSize *= 1 / pinchData.pinchScale;
                    }
                }
            }
        }
    }
}
