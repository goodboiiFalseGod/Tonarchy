using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayReadyToCollectIcon : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPoolInject<AOBalance> _balancePool;
        private EcsPool<Hexagon> _hexPool;

        private EcsFilter _hexFiler;
        private EcsPool<MaxAoBalance> _maxAoBalance;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexPool = world.GetPool<Hexagon>();
            _maxAoBalance = world.GetPool<MaxAoBalance>();
            _hexFiler = world.Filter<Hexagon>().Inc<AOBalance>().Inc<LastAOIncome>().Inc<MaxAoBalance>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexFiler)
            {
                ref AOBalance balance = ref _balancePool.Value.Get(hexEntity);
                ref MaxAoBalance maxBalance = ref _maxAoBalance.Get(hexEntity);
                ref Hexagon hexagon = ref _hexPool.Get(hexEntity);
                
                hexagon.View.CurrencyView.ToggleView(balance.Currency/maxBalance.Value >= 0.7);
            }
        }
    }
}