using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Core.StateMachine;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraUnfocusSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Focused> _focusedPool;
        private EcsFilter _cameraFilter;
        private EcsFilter _hexagonFilter;

        private StateRequester _stateRequester;

        public CameraUnfocusSystem(StateRequester stateRequester)
        {
            _stateRequester = stateRequester;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cameraPool = world.GetPool<CameraComponent>();
            _hexagonPool = world.GetPool<Hexagon>();
            _focusedPool = world.GetPool<Focused>();

            _cameraFilter = world.Filter<CameraComponent>().Inc<Focused>().End();
            _hexagonFilter = world.Filter<Hexagon>().Inc<Clicked>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexEntity);

                foreach (int cameraEntity in _cameraFilter)
                {
                    ref var camera = ref _cameraPool.Get(cameraEntity);

                    _stateRequester.GoToState(StateTrigger.Main);

                    _focusedPool.Del(cameraEntity);
                }
            }
        }
    }
}