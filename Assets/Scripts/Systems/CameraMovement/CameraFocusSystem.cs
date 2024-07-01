using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraFocusSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Camera> _cameraPool;
        private EcsFilter _cameraFilter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;

        private MapConfig _mapConfig;

        public CameraFocusSystem(MapConfig mapConfig)
        {
            _mapConfig = mapConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cameraPool = world.GetPool<Camera>();
            _hexagonPool = world.GetPool<Hexagon>();

            _cameraFilter = world.Filter<Camera>().End();
            _hexagonFilter = world.Filter<Hexagon>().Inc<Clicked>().Inc<Population>().Exc<FogChanged>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexEntity);

                foreach (int cameraEntity in _cameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    camera.CameraView.transform.localPosition = new UnityEngine.Vector3(
                        hexagon.Position.x * _mapConfig.OffsetX,
                        hexagon.Position.y * _mapConfig.OffsetY,
                        camera.CameraView.transform.localPosition.z);
                }
            }
        }
    }
}