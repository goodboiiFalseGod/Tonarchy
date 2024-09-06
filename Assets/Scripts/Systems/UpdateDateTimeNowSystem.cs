using System;
using Leopotam.EcsLite;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateDateTimeNowSystem : IEcsInitSystem, IEcsRunSystem
    {
        public static DateTime Now
        {
            get
            {
                return _now;
            }
        }
        
        private static DateTime _now;
        
        public void Init(IEcsSystems systems)
        {
            _now = DateTime.Now;
        }

        public void Run(IEcsSystems systems)
        {
            _now = DateTime.Now;
        }
    }
}