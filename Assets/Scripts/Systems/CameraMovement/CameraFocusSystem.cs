using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Core.StateMachine;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraFocusSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<CameraFocusOffset> _cameraFocusOffsetPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Focused> _focusedPool;
        private EcsFilter _cameraFilter;
        private EcsFilter _hexagonFilter;
        private EcsFilter _cameraOffsetFilter;

        private MapConfig _mapConfig;
        private StateRequester _stateRequester;

        public CameraFocusSystem(MapConfig mapConfig, StateRequester stateRequester)
        {
            _mapConfig = mapConfig;
            _stateRequester = stateRequester;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cameraPool = world.GetPool<CameraComponent>();
            _hexagonPool = world.GetPool<Hexagon>();
            _cameraFocusOffsetPool = world.GetPool<CameraFocusOffset>();
            _focusedPool = world.GetPool<Focused>();

            _cameraFilter = world.Filter<CameraComponent>().Exc<Focused>().End();
            _hexagonFilter = world.Filter<Hexagon>().Inc<Clicked>().Inc<Population>().Exc<FogChanged>().End();
            _cameraOffsetFilter = world.Filter<CameraFocusOffset>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexEntity);

                foreach(int cameraOffsetEntity in _cameraOffsetFilter)
                {
                    ref var cameraOffset = ref _cameraFocusOffsetPool.Get(cameraOffsetEntity);

                    foreach (int cameraEntity in _cameraFilter)
                    {
                        ref var camera = ref _cameraPool.Get(cameraEntity);

                        camera.CameraView.transform.localPosition = new UnityEngine.Vector3(
                            hexagon.Position.x * _mapConfig.OffsetX,
                            hexagon.Position.y * _mapConfig.OffsetY,
                            camera.CameraView.transform.localPosition.z) + cameraOffset.Value;

                       _stateRequester.GoToState(StateTrigger.HexagonData);

                        _focusedPool.Add(cameraEntity);
                    }
                }

            }
        }
    }
}