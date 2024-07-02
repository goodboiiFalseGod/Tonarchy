using Lean.Touch;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Core.StateMachine;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraUnfocusSystem : IEcsInitSystem
    {
        private EcsPool<CameraComponent> _cameraPool;
        private EcsPool<Focused> _focusedPool;
        private EcsFilter _cameraFilter;

        private StateRequester _stateRequester;
        private ClickHandler _clickHandler;

        public CameraUnfocusSystem(StateRequester stateRequester, ClickHandler clickHandler)
        {
            _stateRequester = stateRequester;
            _clickHandler = clickHandler;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cameraPool = world.GetPool<CameraComponent>();
            _focusedPool = world.GetPool<Focused>();

            _cameraFilter = world.Filter<CameraComponent>().Inc<Focused>().End();

            _clickHandler.Tapped += OnTap;
        }

        public void OnTap(LeanFinger finger)
        {
            if(finger.IsOverGui)
            {
                return;
            }

            foreach (int cameraEntity in _cameraFilter)
            {
                ref var camera = ref _cameraPool.Get(cameraEntity);

                _stateRequester.GoToState(StateTrigger.Main);

                _focusedPool.Del(cameraEntity);
            }
        }
    }
}