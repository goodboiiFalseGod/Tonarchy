using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class CollectAoCurrencyByClickSystem : IEcsInitSystem
    {
        private EcsFilter _focusedHexFilter;
        private EcsPool<AOBalance> _balancePool;
        private EcsFilter _walletFilter;
        private readonly IncomeWindow _incomeWindow;
        private EcsPool<Hexagon> _hexPool;
            
        private readonly IMapService _mapService;

        public CollectAoCurrencyByClickSystem(IncomeWindow incomeWindow, IMapService mapService)
        {
            _mapService = mapService;
            _incomeWindow = incomeWindow;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _balancePool = world.GetPool<AOBalance>();
            _hexPool = world.GetPool<Hexagon>();

            _focusedHexFilter = world.Filter<Focused>().Inc<Hexagon>().Inc<AOBalance>().End();
            _walletFilter = world.Filter<Wallet>().Inc<AOBalance>().End();
            
            _incomeWindow.ButtonBarView.OnWithdraw += HandleWithdraw;
        }

        private void HandleWithdraw()
        {
            foreach (int walletEntity in _walletFilter)
            {
                ref AOBalance walletBalance = ref _balancePool.Get(walletEntity);

                foreach (int hexEntity in _focusedHexFilter)
                {
                    ref AOBalance hexBalance = ref _balancePool.Get(hexEntity);

                    if (hexBalance.Currency <= 0)
                    {
                        return;
                    }

                    ref Hexagon hexagon = ref _hexPool.Get(hexEntity);

                    _mapService.WithdrawIncome(hexagon.Id);
                    walletBalance.Currency += hexBalance.Currency;
                    hexBalance.Currency = 0;
                }
            }
        }
    }
}