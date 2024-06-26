using Lean.Touch;
using System.Collections.Generic;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
    public struct PinchData
    {
        public List<LeanFinger> Fingers;
        public Vector2 pinchScreenCenter;
        public Vector2 screenDelta;
        public float pinchScale;
    }
}
