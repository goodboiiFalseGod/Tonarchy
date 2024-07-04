using Leopotam.EcsLite;
using UnityEngine;
using Tonarchy.MiniGame.Components;
using Unity.Collections.LowLevel.Unsafe;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraFocusOffsetSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<CameraFocusOffset> _cameraFocusOffsetPool;
        private EcsFilter _cameraFilter;
        private EcsFilter _cameraFocusOffsetFilter;
        private HexagonDataUIView _uiView;

        public CameraFocusOffsetSystem(HexagonDataUIView hexagonDataUIView)
        {
            _uiView = hexagonDataUIView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cameraPool = world.GetPool<CameraComponent>();
            _cameraFocusOffsetPool = world.GetPool<CameraFocusOffset>();

            _cameraFilter = world.Filter<CameraComponent>().End();
            _cameraFocusOffsetFilter = world.Filter<CameraFocusOffset>().End();

            foreach (int cameraEntity in _cameraFilter)
            {
                ref var camera = ref _cameraPool.Get(cameraEntity);

                Vector3 worldPosition = camera.CameraView.ScreenToWorldPoint(_uiView.HeroesWindow.Target.transform.position);
                Vector3 offset = camera.CameraView.transform.localPosition - worldPosition;
                Vector3 result = new Vector3(offset.x, offset.y, camera.CameraView.transform.localPosition.z);

                int offsetEntity = world.NewEntity();
                ref CameraFocusOffset cameraOffset = ref _cameraFocusOffsetPool.Add(offsetEntity);

                cameraOffset.Value = result;
            }
        }

        public void Run(IEcsSystems systems) 
        {
            foreach (int cameraEntity in _cameraFilter)
            {
                foreach (int offsetEntity in _cameraFocusOffsetFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    Vector3 worldPosition = camera.CameraView.ScreenToWorldPoint(_uiView.HeroesWindow.Target.transform.position);
                    Vector3 offset = camera.CameraView.transform.localPosition - worldPosition;
                    Vector3 result = new Vector3(offset.x, offset.y, camera.CameraView.transform.localPosition.z);

                    ref CameraFocusOffset cameraOffset = ref _cameraFocusOffsetPool.Get(offsetEntity);

                    cameraOffset.Value = result;
                }
            }

        }
    }
}