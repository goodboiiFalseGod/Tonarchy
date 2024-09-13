using System;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class LoadFyreSystem : IEcsInitSystem
    {
        private readonly FyreCurrencyView _fyreCurrencyView;
        private readonly UserRequests _userRequests;
        
        private EcsPool<Global> _globalPool;
        private EcsPool<SavableEntity> _saveableEntityPool;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;

        public LoadFyreSystem(FyreCurrencyView fyreCurrencyView, UserRequests userRequests)
        {
            _fyreCurrencyView = fyreCurrencyView;
            _userRequests = userRequests;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _globalPool = world.GetPool<Global>();
            _fyreCurrencyPool = world.GetPool<FyreCurrency>();
            
            GetFyre();
        }
        
        private async void GetFyre()
        {
            UserDTO answer = await _userRequests.GetUserInfo();
            InitFyre(answer.User.Fyre);
        }
        
        private void InitFyre(long fyreValue)
        {
            int newEntity = _fyreCurrencyPool.GetWorld().NewEntity();
            _globalPool.Add(newEntity);
            ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Add(newEntity);
            fyreCurrency.Currency = (int)fyreValue;
            fyreCurrency.NextIncomeTime = DateTime.Now;
            _fyreCurrencyView.SetCurrency(fyreCurrency.Currency);
        }
    }
}