using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Services.Implementation;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class LevelUpHexagonSystem : IEcsInitSystem
    {
        private EcsFilter _hexFilter;
        private EcsFilter _levelUpTable;
        private EcsFilter _walletFilter;

        private EcsPool<Level> _levelPool;
        private EcsPool<AOBalance> _balancePool;
        private EcsPoolInject<HexLevelUpdated> _hexLevelUpdatePool;
        private IncomeWindow _incomeWindow;

        private IBalanceService _balanceService;

        public LevelUpHexagonSystem(IncomeWindow incomeWindow, IBalanceService balanceService)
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
            _hexFilter = world.Filter<Hexagon>().Inc<Level>().Inc<Selected>().End();

            _incomeWindow.ButtonBarView.OnLevelUp += HandleLevelUp;
        }

        private void HandleLevelUp()
        {
            foreach (int walletEntity in _walletFilter)
            {
                ref AOBalance balance = ref _balancePool.Get(walletEntity);

                foreach (int hexEntity in _hexFilter)
                {
                    ref Level level = ref _levelPool.Get(hexEntity);

                    int price = _balanceService.AoToLvlUp[level.Value].AoNeeded;

                    if (!(balance.Currency < price || level.Value == 4))
                    {
                        level.Value += 1;
                        balance.Currency -= price;
                        _hexLevelUpdatePool.Value.Add(hexEntity);
                    }
                }
            }

        }
    }
}