using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdaLevelUpButtonTextSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Level> _levelPool;
        private EcsPool<HexLevelTable> _levelTable;
        private EcsPool<AOBalance> _balancePool;
        private EcsFilter _hexFilter;
        private EcsFilter _tableFilter;
        private EcsFilter _walletFilter;
        private IncomeWindow _incomeWindow;

        public UpdaLevelUpButtonTextSystem(IncomeWindow incomeWindow)
        {
            _incomeWindow = incomeWindow;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _levelPool = world.GetPool<Level>();
            _levelTable = world.GetPool<HexLevelTable>();
            _balancePool = world.GetPool<AOBalance>();

            _walletFilter = world.Filter<Wallet>().Inc<AOBalance>().End();
            _tableFilter = world.Filter<HexLevelTable>().End();
            _hexFilter = world.Filter<Level>().Inc<Hexagon>().Inc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int tableEntity in _tableFilter)
            {
                ref HexLevelTable table = ref _levelTable.Get(tableEntity);

                foreach (int hexEntity in _hexFilter)
                {
                    ref Level level = ref _levelPool.Get(hexEntity);
                    _incomeWindow.LevelUpButtonView.SetText(table.Value[level.Value - 1].HexLvl, table.Value[level.Value - 1].AoNeeded);

                    foreach (int walletEntity in _walletFilter)
                    {
                        ref AOBalance wallet = ref _balancePool.Get(walletEntity);

                        if (wallet.Currency > table.Value[level.Value - 1].AoNeeded)
                        {
                            _incomeWindow.LevelUpButtonView.SetTransparency(1);
                        }
                        else
                        {
                            _incomeWindow.LevelUpButtonView.SetTransparency(0.25f);
                        }
                    }
                }
            }
        }
    }
}