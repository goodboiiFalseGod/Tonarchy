using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateAORecordSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<MaxAchievedAO> _maxAchievedAoPool;
        private EcsPool<AOIncome> _aoIncomePool;
        private EcsPool<SavableEntity> _savableEntityPool;

        private EcsFilter _maxAchievedAoFilter;
        private EcsFilter _aoIncomeFilter;
        
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            _maxAchievedAoPool = world.GetPool<MaxAchievedAO>();
            _aoIncomePool = world.GetPool<AOIncome>();
            _savableEntityPool = world.GetPool<SavableEntity>();

            _maxAchievedAoFilter = world.Filter<MaxAchievedAO>().End();
            _aoIncomeFilter = world.Filter<AOIncome>().End();

            if (_maxAchievedAoFilter.GetEntitiesCount() <= 0)
            {
                int newEntity = world.NewEntity();
                ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Add(newEntity);
                maxAchievedAo.MaxAchievedAo = 0;
                maxAchievedAo.LastRecord = 0;
                _savableEntityPool.Add(newEntity);
            }
            else
            {
                foreach (int maxAchievedAoEntity in _maxAchievedAoFilter)
                {
                    _savableEntityPool.Add(maxAchievedAoEntity);
                }
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int maxAchievedAoEntity in _maxAchievedAoFilter)
            {
                ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Get(maxAchievedAoEntity);

                if (maxAchievedAo.MaxAchievedAo < CalculateMapIncome())
                {
                    maxAchievedAo.MaxAchievedAo = CalculateMapIncome();
                }
            }
        }
        
        private float CalculateMapIncome()
        {
            float income = 0;
            
            foreach (int aoIncomeEntity in _aoIncomeFilter)
            {
                ref AOIncome aoIncome = ref _aoIncomePool.Get(aoIncomeEntity);
                
                income += aoIncome.IncomeValue;
            }

            return income;
        }
    }
}