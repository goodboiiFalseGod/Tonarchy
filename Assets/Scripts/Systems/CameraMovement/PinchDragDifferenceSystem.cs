using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class PinchDragDifferenceSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _pinchDataFilter;
        private EcsFilter _cameraFilter;
        private EcsPool<PinchData> _pinchDataPool;
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<Movable> _movablePool;
        private EcsPool<Zoomable> _zoomablePool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _cameraFilter = world.Filter<CameraComponent>().End();
            _pinchDataFilter = world.Filter<PinchData>().End();

            _pinchDataPool = world.GetPool<PinchData>();
            _cameraPool = world.GetPool<CameraComponent>();

            _movablePool = world.GetPool<Movable>();
            _zoomablePool = world.GetPool<Zoomable>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int pinchEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchEntity);

                foreach (int cameraEntity in _cameraFilter)
                {
                    ref CameraComponent camera = ref _cameraPool.Get(cameraEntity);

                    if (pinchData.Fingers.Count != 2)
                    {
                        _zoomablePool.Del(cameraEntity);
                        _movablePool.Del(cameraEntity);
                        continue;
                    }                                   

                    if(pinchData.screenDelta.magnitude > 0)
                    {
                        if (_movablePool.Has(cameraEntity)) continue;

                        _movablePool.Add(cameraEntity);
                    }
                    else
                    {
                        _movablePool.Del(cameraEntity);
                    }

                    //default pinch scale value = 1
                    if (!AreFloatsApproximatelyEqual(1, pinchData.pinchScale, 0))
                    {
                        if (_zoomablePool.Has(cameraEntity)) continue;
                        _zoomablePool.Add(cameraEntity);
                    }
                    else
                    {
                        _zoomablePool.Del(cameraEntity);
                    }
                }                    
            }
        }

        public bool AreFloatsApproximatelyEqual(float value1, float value2, float percentageThreshold)
        {
            float difference = UnityEngine.Mathf.Abs(value1 - value2);
            float percentageDifference = (difference / UnityEngine.Mathf.Abs(value1)) * 100.0f;
            return percentageDifference <= percentageThreshold;
        }
    }
}
