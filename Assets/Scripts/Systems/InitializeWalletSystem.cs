using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class InitializeWalletSystem : IEcsInitSystem
    {
        private EcsPool<Wallet> _walletPool;
        private EcsPool<AOBalance> _balancePool;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _walletPool = world.GetPool<Wallet>();
            _balancePool = world.GetPool<AOBalance>();
            int newEntity = world.NewEntity();
            
            _walletPool.Add(newEntity);

            ref AOBalance aoBalance = ref _balancePool.Add(newEntity);
            aoBalance.Currency = 0;
        }
    }
}