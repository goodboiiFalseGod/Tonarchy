using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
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
        private EcsPool<HexLevelTable> _levelTablePool;
        private EcsPoolInject<HexLevelUpdated> _hexLevelUpdatePool;
        private IncomeWindow _incomeWindow;

        public LevelUpHexagonSystem(IncomeWindow incomeWindow)
        {
            _incomeWindow = incomeWindow;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _levelPool = world.GetPool<Level>();
            _balancePool = world.GetPool<AOBalance>();
            _levelTablePool = world.GetPool<HexLevelTable>();

            _walletFilter = world.Filter<Wallet>().Inc<AOBalance>().End();
            _levelUpTable = world.Filter<HexLevelTable>().End();
            _hexFilter = world.Filter<Hexagon>().Inc<Level>().Inc<Selected>().End();

            _incomeWindow.ButtonBarView.OnLevelUp += HandleLevelUp;
        }

        private void HandleLevelUp()
        {
            foreach (int talbeEntity in _levelUpTable)
            {
                ref HexLevelTable table = ref _levelTablePool.Get(talbeEntity);

                foreach (int walletEntity in _walletFilter)
                {
                    ref AOBalance balance = ref _balancePool.Get(walletEntity);

                    foreach (int hexEntity in _hexFilter)
                    {
                        ref Level level = ref _levelPool.Get(hexEntity);

                        int price = table.Value[level.Value].AoNeeded;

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
}