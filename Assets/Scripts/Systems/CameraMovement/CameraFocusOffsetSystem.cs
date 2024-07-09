using Leopotam.EcsLite;
using UnityEngine;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;
using Unity.Collections.LowLevel.Unsafe;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraFocusOffsetSystem : IEcsInitSystem
    {
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<CameraFocusOffset> _cameraFocusOffsetPool;
        private EcsFilter _cameraFilter;
        private EcsFilter _cameraFocusOffsetFilter;
        private HeroesWindow _heroesWindow;

        public CameraFocusOffsetSystem(HeroesWindow heroesWindow)
        {
            _heroesWindow = heroesWindow;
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

                Vector3 worldPosition = camera.CameraView.ScreenToWorldPoint(_heroesWindow.Target.transform.position);
                Vector3 offset = camera.CameraView.transform.localPosition - worldPosition;
                Vector3 result = new Vector3(offset.x, offset.y, 0);

                int offsetEntity = world.NewEntity();
                ref CameraFocusOffset cameraOffset = ref _cameraFocusOffsetPool.Add(offsetEntity);

                cameraOffset.Value = result;
            }
        }
    }
}