using Components;
using Lean.Touch;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class HexagonClickInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsFilter _newHexFilter;
        private EcsFilter _pinchDataFilter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Clicked> _clickedPool;
        private EcsPool<Held> _heldPool;
        private EcsPool<PinchData> _pinchDataPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _clickedPool = world.GetPool<Clicked>();
            _heldPool = world.GetPool<Held>();
            _pinchDataPool = world.GetPool<PinchData>();

            _filter = world.Filter<Hexagon>().Exc<Service>().End();
            _newHexFilter = world.Filter<New>().Inc<Hexagon>().End();
            _pinchDataFilter = world.Filter<PinchData>().End();

            InitializeClicks(_filter);
        }
        
        public void Run(IEcsSystems systems)
        {
            InitializeClicks(_newHexFilter);
        }

        private void InitializeClicks(EcsFilter filter)
        {
            foreach(int hexEntity in filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(hexEntity);
                
                hex.View.Clicked += (finger) => OnClick(finger, hexEntity);
                hex.View.Held += (finger) => OnHeld(finger, hexEntity);
            }
        }

        private void OnClick(LeanFinger leanFinger, int hexagonEntity)
        {
            foreach (int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                if (!pinchData.Fingers.Contains(leanFinger)  || _clickedPool.Has(hexagonEntity))
                {
                    return;
                }
                
                _clickedPool.Add(hexagonEntity);
            }
        }

        private void OnHeld(LeanFinger leanFinger, int hexagonEntity)
        {
            foreach (int pinchDataEntity in _pinchDataFilter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(pinchDataEntity);

                if (!pinchData.Fingers.Contains(leanFinger) || _heldPool.Has(hexagonEntity))
                {
                    return;
                }
                
                _heldPool.Add(hexagonEntity);
            }
        }

    }
}
