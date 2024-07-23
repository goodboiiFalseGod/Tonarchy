using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class InitializeWalletSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsWorld _world;
        
        private EcsPool<Wallet> _walletPool;
        private EcsPool<AOBalance> _balancePool;

        public InitializeWalletSystem()
        {
            
        }
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _walletPool = _world.GetPool<Wallet>();
            _balancePool = _world.GetPool<AOBalance>();
        }
        
        public void Run(IEcsSystems systems)
        {
            InitWallet();
        }
        
        private void InitWallet()
        {
            int newEntity = _world.NewEntity();
            
            _walletPool.Add(newEntity);

            ref AOBalance aoBalance = ref _balancePool.Add(newEntity);
            aoBalance.Currency = 0;
        }
    }
}