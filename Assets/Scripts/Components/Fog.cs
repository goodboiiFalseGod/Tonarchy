using System;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct Fog
    {
        public int Current;
        public int Max;
        public float Progress;
        public float Defence;
    }
}
