using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayAOSum : IEcsInitSystem, IEcsRunSystem
    {
        
        private EcsPool<HexagonIncome> _aoIncomePool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _aoIncomeFilter;
        
        private readonly AOAdjencyView _aoAdjencyView;

        public DisplayAOSum(AOAdjencyView aoAdjencyView, MapConfig mapConfig)
        {
            _aoAdjencyView = aoAdjencyView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            
            _aoIncomePool = world.GetPool<HexagonIncome>();
            _aoIncomeFilter = world.Filter<HexagonIncome>().Inc<Global>().End();
        }

        public void Run(IEcsSystems systems)
        { 
            foreach (int aoIncomeEntity in _aoIncomeFilter)
            {
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(aoIncomeEntity);
                
                _aoAdjencyView.SetCurrency(hexagonIncome.IncomeValue);
            }
        }
    }
}