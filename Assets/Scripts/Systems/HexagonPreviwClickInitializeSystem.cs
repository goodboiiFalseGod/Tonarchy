using Lean.Touch;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class HexagonPreviwClickInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsFilter _newHexFilter;
        private EcsFilter _pinchDataFilter;
        private EcsPool<HexagonPreview> _hexagonPool;
        private EcsPool<Clicked> _clickedPool;
        private EcsPool<Held> _heldPool;
        private EcsPool<PinchData> _pinchDataPool;
        private EcsWorld _world;

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _hexagonPool = _world.GetPool<HexagonPreview>();
            _clickedPool = _world.GetPool<Clicked>();
            _heldPool = _world.GetPool<Held>();
            _pinchDataPool = _world.GetPool<PinchData>();

            _filter = _world.Filter<HexagonPreview>().End();
            _newHexFilter = _world.Filter<New>().Inc<HexagonPreview>().End();
            _pinchDataFilter = _world.Filter<PinchData>().End();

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
                ref HexagonPreview hex = ref _hexagonPool.Get(hexEntity);
                
                hex.View.Clicked += (finger) => OnClick(finger, hexEntity);
                //hex.View.Held += (finger) => OnHeld(finger, hexEntity);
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
