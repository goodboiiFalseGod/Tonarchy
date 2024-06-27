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
        private Vector3 remainingScale;
        private float damping = 1f;

        private EcsPool<Components.Camera> _cameraPool;
        private EcsPool<PinchData> _pinchDataPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _pinchDataPool = world.GetPool<PinchData>();
            _cameraPool = world.GetPool<Components.Camera>();

            _pinchDataFilter = world.Filter<PinchData>().End();
            _cameraFilter = world.Filter<Components.Camera>().Inc<Zoomable>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                foreach (int cameraEntity in _cameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    var oldScale = camera.CameraView.transform.localPosition;

                    if (pinchData.pinchScale != 1.0f)
                    {
                        pinchData.pinchScale = Mathf.Pow(pinchData.pinchScale, 1);

                        camera.CameraView.orthographicSize *= 1 / pinchData.pinchScale;

                        remainingScale += camera.CameraView.transform.localPosition - oldScale;
                    }

                    var factor = CwHelper.DampenFactor(damping, Time.deltaTime);
                    var newRemainingScale = Vector3.Lerp(remainingScale, Vector3.zero, factor);
                    camera.CameraView.transform.localPosition = oldScale + remainingScale - newRemainingScale;
                    remainingScale = newRemainingScale;
                }
            }
        }
    }
}
