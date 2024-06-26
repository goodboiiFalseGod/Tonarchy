using Lean.Touch;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class FingerPinchSystem : IEcsInitSystem, IEcsRunSystem
    {
        private LeanFingerFilter Use = new LeanFingerFilter(true);
        private EcsFilter _filter;
        private EcsPool<PinchData> _pinchDataPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _pinchDataPool = world.GetPool<PinchData>();

            int entity = world.NewEntity();

            _pinchDataPool.Add(entity);

            _filter = world.Filter<PinchData>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(entity);

                pinchData.Fingers = Use.UpdateAndGetFingers();
                pinchData.pinchScale = LeanGesture.GetPinchScale(pinchData.Fingers);
                pinchData.pinchScreenCenter = LeanGesture.GetScreenCenter(pinchData.Fingers);
                pinchData.screenDelta = LeanGesture.GetScreenDelta(pinchData.Fingers);
            }
        }
    }
}
