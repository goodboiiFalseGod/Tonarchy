using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class CollectAoCurrencyByClickSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _clickedHexFilter;
        private EcsPool<AOBalance> _balancePool;
        private EcsFilter _walletFilter;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _balancePool = world.GetPool<AOBalance>();

            _clickedHexFilter = world.Filter<Clicked>().Inc<Hexagon>().Inc<AOBalance>().End();
            _walletFilter = world.Filter<Wallet>().Inc<AOBalance>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int walletEntity in _walletFilter)
            {
                ref AOBalance walletBalance = ref _balancePool.Get(walletEntity);

                foreach (int hexEntity in _clickedHexFilter)
                {
                    ref AOBalance hexBalance = ref _balancePool.Get(hexEntity);

                    if (hexBalance.Currency <= 0)
                    {
                        return;
                    }

                    walletBalance.Currency += hexBalance.Currency;
                    hexBalance.Currency = 0;
                }
            }
        }
    }
}