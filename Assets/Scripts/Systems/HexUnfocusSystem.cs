using Lean.Touch;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Core.StateMachine;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class HexUnfocusSystem : IEcsInitSystem
    {
        private EcsPool<Focused> _focusedPool;
        private EcsFilter _hexFilter;

        private ClickHandler _clickHandler;

        public HexUnfocusSystem(ClickHandler clickHandler)
        {
            _clickHandler = clickHandler;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _focusedPool = world.GetPool<Focused>();

            _hexFilter = world.Filter<Hexagon>().Inc<Focused>().End();

            _clickHandler.Tapped += OnTap;
        }

        public void OnTap(LeanFinger finger)
        {
            if(finger.IsOverGui)
            {
                return;
            }

            foreach (int cameraEntity in _hexFilter)
            {
                _focusedPool.Del(cameraEntity);
            }
        }
    }
}