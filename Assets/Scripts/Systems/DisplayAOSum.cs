using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayAOSum : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<AOIncome> _aoIncomePool;
        private EcsFilter _aoIncomeFilter;
        
        private readonly AOCurrencyView _aoCurrencyView;

        public DisplayAOSum(AOCurrencyView aoCurrencyView)
        {
            _aoCurrencyView = aoCurrencyView;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _aoIncomePool = world.GetPool<AOIncome>();
            _aoIncomeFilter = world.Filter<AOIncome>().End();
        }

        public void Run(IEcsSystems systems)
        {
            float mapIncome = 0;
            
            foreach (int aoIncomeEntity in _aoIncomeFilter)
            {
                ref AOIncome aoIncome = ref _aoIncomePool.Get(aoIncomeEntity);
                
                mapIncome += aoIncome.Value;
            }

            _aoCurrencyView.SetCurrency(mapIncome);
        }
    }
}