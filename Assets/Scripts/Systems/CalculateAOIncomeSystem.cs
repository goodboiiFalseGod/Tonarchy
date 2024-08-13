using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class CalculateAOIncomeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HexagonIncome> _aoIncomePool;
        private EcsPool<Global> _globalPool;
        private EcsFilter _aoIncomeFilter;
        private EcsFilter _globalAoIncomeFilter;
        private EcsFilter _newHexagonFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _aoIncomePool = world.GetPool<HexagonIncome>();
            _aoIncomeFilter = world.Filter<HexagonIncome>().Exc<Global>().End();
            _globalPool = world.GetPool<Global>();
            _globalAoIncomeFilter = world.Filter<HexagonIncome>().Inc<Global>().End();
            _newHexagonFilter = world.Filter<Hexagon>().Inc<New>().End();

            int globalAoEntity = world.NewEntity();
            ref HexagonIncome hexagonIncome = ref _aoIncomePool.Add(globalAoEntity);
            _globalPool.Add(globalAoEntity);
            hexagonIncome.IncomeValue = CalculateMapIncome();
        }
        
        public void Run(IEcsSystems systems)
        {
            if (_newHexagonFilter.GetEntitiesCount() == 0) 
            {
                return;
            }
            
            foreach (int globalAoEntity in _globalAoIncomeFilter)
            {
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(globalAoEntity);

                hexagonIncome.IncomeValue = CalculateMapIncome();
            }
        }
        
        private float CalculateMapIncome()
        {
            float income = 0;
            
            foreach (int aoIncomeEntity in _aoIncomeFilter)
            {
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(aoIncomeEntity);
                if (hexagonIncome.FyreIncome)
                {
                    continue;
                }
                income += hexagonIncome.IncomeValue;
            }

            return income;
        }
    }
}