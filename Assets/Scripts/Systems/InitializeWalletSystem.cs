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
        
        private Task<UserDTO> _getUserInfoTask;

        private bool _stop;
        private readonly UserRequests _userRequests;

        public InitializeWalletSystem(UserRequests userRequests)
        {
            _userRequests = userRequests;
        }
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _walletPool = _world.GetPool<Wallet>();
            _balancePool = _world.GetPool<AOBalance>();

            _getUserInfoTask = GetUserInfo().AsTask();
        }
        
        public void Run(IEcsSystems systems)
        {
            if (!_getUserInfoTask.IsCompleted || _stop)
            {
                return;
            }

            InitWallet(_getUserInfoTask.Result);
            _stop = true;
        }
        
        private void InitWallet(UserDTO userDto)
        {
            int newEntity = _world.NewEntity();
            
            _walletPool.Add(newEntity);

            ref AOBalance aoBalance = ref _balancePool.Add(newEntity);
            aoBalance.Currency = (int) userDto.Wallet;
        }
        
        private async UniTask<UserDTO> GetUserInfo()
        {
            return await _userRequests.GetUserInfo();
        }
    }
}