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
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<PinchData> _pinchDataPool;


        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _pinchDataPool = world.GetPool<PinchData>();
            _cameraPool = world.GetPool<CameraComponent>();

            _pinchDataFilter = world.Filter<PinchData>().End();
            _cameraFilter = world.Filter<CameraComponent>().Inc<Movable>().Exc<Focused>().End();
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
                    
                foreach (int cameraEntity in _cameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    if (pinchData.screenDelta != Vector2.zero)
                    {
                        var screenPoint = camera.CameraView.WorldToScreenPoint(camera.CameraView.transform.position);
                        screenPoint -= (Vector3)pinchData.screenDelta;

                        Vector3 newPosition = camera.CameraView.ScreenToWorldPoint(screenPoint);

                        newPosition.x = newPosition.x;
                        newPosition.y = newPosition.y;

                        camera.CameraView.transform.position = newPosition;
                    }
                }


            }
        }
    }
}
