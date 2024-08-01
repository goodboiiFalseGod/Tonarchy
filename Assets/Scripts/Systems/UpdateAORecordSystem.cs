using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateAORecordSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<MaxAchievedAO> _maxAchievedAoPool;
        private EcsPool<AOIncome> _aoIncomePool;

        private EcsFilter _maxAchievedAoFilter;
        private EcsFilter _aoIncomeFilter;
        
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            _maxAchievedAoPool = world.GetPool<MaxAchievedAO>();
            _aoIncomePool = world.GetPool<AOIncome>();

            _maxAchievedAoFilter = world.Filter<MaxAchievedAO>().End();
            _aoIncomeFilter = world.Filter<AOIncome>().End();
            
            int newEntity = world.NewEntity();
            ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Add(newEntity);
            maxAchievedAo.Value = 0;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int maxAchievedAoEntity in _maxAchievedAoFilter)
            {
                ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Get(maxAchievedAoEntity);

                if (maxAchievedAo.Value < CalculateMapIncome())
                {
                    maxAchievedAo.Value = CalculateMapIncome();
                }
            }
        }
        
        private float CalculateMapIncome()
        {
            float income = 0;
            
            foreach (int aoIncomeEntity in _aoIncomeFilter)
            {
                ref AOIncome aoIncome = ref _aoIncomePool.Get(aoIncomeEntity);
                
                income += aoIncome.Value;
            }

            return income;
        }
    }
}