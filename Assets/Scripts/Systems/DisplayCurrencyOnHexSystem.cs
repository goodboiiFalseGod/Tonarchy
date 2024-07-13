using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayCurrencyOnHexSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPoolInject<AOBalance> _balancePool;

        private EcsFilter _hexFiler;
        private IncomeWindow _incomeWindow;

        public DisplayCurrencyOnHexSystem(IncomeWindow incomeWindow)
        {
            _incomeWindow = incomeWindow;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexFiler = world.Filter<Focused>().Inc<Hexagon>().Inc<AOBalance>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexFiler)
            {
                ref AOBalance balance = ref _balancePool.Value.Get(hexEntity);
                _incomeWindow.IncomeCounter.SetCount(balance.Currency);
            }
        }
    }
}