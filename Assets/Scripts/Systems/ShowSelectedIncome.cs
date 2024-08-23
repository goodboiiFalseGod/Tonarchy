using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class ShowSelectedIncome : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<HexagonIncome> _hexagonIncomePool;

        private EcsFilter _selectedHexagonFilter;
        private EcsFilter _hexagonFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonIncomePool = world.GetPool<HexagonIncome>();

            _hexagonFilter = world.Filter<Hexagon>().Inc<HexagonIncome>().Exc<Selected>().End();
            _selectedHexagonFilter = world.Filter<Hexagon>().Inc<HexagonIncome>().Inc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int selectedHexagonFilter in _selectedHexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(selectedHexagonFilter);
                ref HexagonIncome hexagonIncome = ref _hexagonIncomePool.Get(selectedHexagonFilter);

                hexagon.View.DrawIncome(hexagonIncome.IncomeValue, hexagonIncome.FyreIncome);
            }
        }
    }
}