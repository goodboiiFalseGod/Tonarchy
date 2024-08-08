using System.Collections.Generic;
using System.Linq;
using Lean.Touch;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class FingerPinchSystem : IEcsInitSystem, IEcsRunSystem
    {
        private LeanFingerFilter Use = new LeanFingerFilter(true);
        private EcsFilter _filter;
        private EcsPool<PinchData> _pinchDataPool;

        private readonly Dictionary<LeanFinger, float> _fingersInactiveTime = new();

        private Text _text;

        public FingerPinchSystem(Text text)
        {
            _text = text;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _pinchDataPool = world.GetPool<PinchData>();

            int entity = world.NewEntity();

            ref PinchData pinchData = ref _pinchDataPool.Add(entity);
            UpdatePinchData(ref pinchData);

            _filter = world.Filter<PinchData>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref PinchData pinchData = ref _pinchDataPool.Get(entity);

                UpdatePinchData(ref pinchData);
            }
        }

        private void UpdatePinchData(ref PinchData pinchData)
        {
            pinchData.Fingers = Use.UpdateAndGetFingers();

            _text.text = string.Empty;
            
            foreach (LeanFinger finger in Use.UpdateAndGetFingers())
            {
                _text.text += finger.ScreenPosition.ToString() + "\n";
            }

            CalculateFingersInactiveTime(ref pinchData);
            RemovePhantomFinger(ref pinchData);
                
            pinchData.pinchScale = LeanGesture.GetPinchScale(pinchData.Fingers);
            pinchData.pinchScreenCenter = LeanGesture.GetScreenCenter(pinchData.Fingers);
            pinchData.screenDelta = LeanGesture.GetScreenDelta(pinchData.Fingers);
        }

        private void RemovePhantomFinger(ref PinchData pinchData)
        {
            foreach (KeyValuePair<LeanFinger, float> pair in _fingersInactiveTime.Where(pair => pair.Value >= 4f))
            {
                pinchData.Fingers.Remove(pair.Key);
            }
        }

        private void CalculateFingersInactiveTime(ref PinchData pinchData)
        {
            List<LeanFinger> fingersToRemove = new List<LeanFinger>();
            
            foreach (LeanFinger leanFinger in pinchData.Fingers)
            {
                if (leanFinger.ScreenDelta.sqrMagnitude > 0f)
                {
                    _fingersInactiveTime[leanFinger] = 0f;
                    continue;
                }

                if (!_fingersInactiveTime.ContainsKey(leanFinger))
                {
                    _fingersInactiveTime[leanFinger] = 0f;
                }

                _fingersInactiveTime[leanFinger] += Time.deltaTime;
            }
            
            foreach (var key in _fingersInactiveTime.Keys)
            {
                if (!pinchData.Fingers.Contains(key))
                {
                    fingersToRemove.Add(key);
                }
            }
            
            foreach (var finger in fingersToRemove)
            {
                _fingersInactiveTime.Remove(finger);
            }
        }
    }
}
