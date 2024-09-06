using System;
using Components;
using Leopotam.EcsLite;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateDateTimeNowSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<DateTimeNow> _dateTimeNowPool;
        private EcsFilter _dateTimeFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _dateTimeNowPool = world.GetPool<DateTimeNow>();
            _dateTimeFilter = world.Filter<DateTimeNow>().End();

            int newEntity = world.NewEntity();
            ref DateTimeNow dateTimeNow = ref _dateTimeNowPool.Add(newEntity);
            
            dateTimeNow.DateTime = DateTime.Now;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int dateTimeEntity in _dateTimeFilter)
            {
                ref DateTimeNow dateTimeNow = ref _dateTimeNowPool.Get(dateTimeEntity);
                dateTimeNow.DateTime = DateTime.Now;
            }
        }
    }
}