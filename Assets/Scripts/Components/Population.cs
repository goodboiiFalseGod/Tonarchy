using System;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct Population
    {
        public int Current;
        public int Max;

        public float TimeFromLastTick;
        public float ProgressToNewPop;
    }
}
