using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayAOWalletSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _walletFilter;
        private EcsPool<AOBalance> _balancePool;
        private readonly AOCurrencyView _aoCurrencyView;
        
        public DisplayAOWalletSystem(AOCurrencyView currencyView)
        {
            _aoCurrencyView = currencyView;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _balancePool = world.GetPool<AOBalance>();

            _walletFilter = world.Filter<Wallet>().Inc<AOBalance>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int walletEntity in _walletFilter)
            {
                ref AOBalance balance = ref _balancePool.Get(walletEntity);
                
                _aoCurrencyView.SetCurrency(balance.Currency);
            }
        }
    }
}