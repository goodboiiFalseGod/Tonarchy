using DG.Tweening;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Core.StateMachine;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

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
        private HexagonDataUIView _uiView;

        private MapConfig _mapConfig;
        private StateRequester _stateRequester;

        public CameraFocusSystem(MapConfig mapConfig, StateRequester stateRequester, HexagonDataUIView uiView)
        {
            _mapConfig = mapConfig;
            _stateRequester = stateRequester;
            _uiView = uiView;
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
                    ref CameraFocusOffset cameraOffset = ref _cameraFocusOffsetPool.Get(cameraOffsetEntity);

                    foreach (int cameraEntity in _cameraFilter)
                    {
                        ref CameraComponent camera = ref _cameraPool.Get(cameraEntity);

                        Vector3 worldPosition = camera.CameraView.ScreenToWorldPoint(_uiView.HeroesWindow.Target.transform.position);
                        Vector3 offset = camera.CameraView.transform.localPosition - worldPosition;
                        Vector3 result = new Vector3(offset.x, offset.y, camera.CameraView.transform.localPosition.z);

                        cameraOffset.Value = result;

                        Vector3 position = new Vector3(
                            hexagon.Position.x * _mapConfig.OffsetX,
                            hexagon.Position.y * _mapConfig.OffsetY,
                            camera.CameraView.transform.localPosition.z) + cameraOffset.Value;
                        camera.CameraView.transform.DOLocalMove(position, .33f);

                       _stateRequester.GoToState(StateTrigger.HexagonData);

                        _focusedPool.Add(cameraEntity);
                        _focusedPool.Add(hexEntity);
                    }
                }

            }
        }
    }
}