using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayAOIncomeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<LastAOIncome> _lastAoIncomePool;
        private EcsFilter _selectedHexFilter;
            
        private IncomeCounter _incomeView;

        public DisplayAOIncomeSystem(IncomeCounter incomeView)
        {
            _incomeView = incomeView;
        }


        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _lastAoIncomePool = world.GetPool<LastAOIncome>();

            _selectedHexFilter = world.Filter<Selected>().Inc<LastAOIncome>().End();
            
            _incomeView.SetCount(0);
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _selectedHexFilter)
            {
                ref LastAOIncome lastAOIncome = ref _lastAoIncomePool.Get(hexEntity);
                _incomeView.SetCount((int) (lastAOIncome.Value * 60f));
            }
        }
    }
}