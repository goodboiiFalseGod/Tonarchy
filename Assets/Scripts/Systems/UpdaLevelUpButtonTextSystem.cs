using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Implementation;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdaLevelUpButtonTextSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Level> _levelPool;
        private EcsPool<AOBalance> _balancePool;
        private EcsFilter _hexFilter;
        private EcsFilter _tableFilter;
        private EcsFilter _walletFilter;
        private IncomeWindow _incomeWindow;

        private IBalanceService _balanceService;

        public UpdaLevelUpButtonTextSystem(IncomeWindow incomeWindow, IBalanceService balanceService)
        {
            _incomeWindow = incomeWindow;
            _balanceService = balanceService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _levelPool = world.GetPool<Level>();
            _balancePool = world.GetPool<AOBalance>();

            _walletFilter = world.Filter<Wallet>().Inc<AOBalance>().End();
            _hexFilter = world.Filter<Level>().Inc<Hexagon>().Inc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexFilter)
            {
                ref Level level = ref _levelPool.Get(hexEntity);

                foreach (int walletEntity in _walletFilter)
                {
                    ref AOBalance wallet = ref _balancePool.Get(walletEntity);

                    if (level.Value == 4)
                    {
                        _incomeWindow.ButtonBarView.ToggleLevelUpButton(false);
                        continue;
                    }
                    
                    if (wallet.Currency > _balanceService.AoToLvlUp[level.Value - 1].AoNeeded)
                    {
                        _incomeWindow.ButtonBarView.ToggleLevelUpButton(true);
                    }
                    else
                    {
                        _incomeWindow.ButtonBarView.ToggleLevelUpButton(false);
                    }
                }
            }
            
        }
    }
}