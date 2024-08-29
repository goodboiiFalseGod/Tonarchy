using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class HexSelectionOnClickSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _clickedFilter;
        private EcsFilter _heldFilter;
        private EcsFilter _selectedFilter;
        private EcsFilter _previewFilter;
        private IncomeViewPool _incomeViewPool;
        
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Selected> _selectedPool;

        private EcsWorld _world;

        public HexSelectionOnClickSystem(IncomeViewPool incomeViewPool)
        {
            _incomeViewPool = incomeViewPool;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _clickedFilter = _world.Filter<Hexagon>().Inc<Clicked>().End();
            _heldFilter = _world.Filter<Hexagon>().Inc<Held>().End();
            _selectedFilter = _world.Filter<Hexagon>().Inc<Selected>().End();
            _previewFilter = _world.Filter<HexagonPreview>().End();
            
            _hexagonPool = _world.GetPool<Hexagon>();
            _selectedPool = _world.GetPool<Selected>();
        }

        public void Run(IEcsSystems systems)
        {
            if (_clickedFilter.GetEntitiesCount() < 1 && _heldFilter.GetEntitiesCount() < 1)
            {
                return;
            }

            if (_previewFilter.GetEntitiesCount() > 0)
            {
                return;
            }

            foreach (int clickedHexagon in _clickedFilter)
            {
                if (_selectedPool.Has(clickedHexagon))
                {
                    RemoveSelection();
                    _incomeViewPool.HideAll();
                    return;
                }
            }
            
            RemoveSelection();
            AddSelection(_clickedFilter);
            AddSelection(_heldFilter);
        }

        private void AddSelection(EcsFilter filter)
        {
            foreach (int entity in filter)
            {
                _hexagonPool.Get(entity).View.SetSelection(SelectionView.SelectionType.Green);
                _incomeViewPool.ShowIncome(_world, _hexagonPool.Get(entity).Position);
                _selectedPool.Add(entity);
                HapticFeedback.TriggerHapticFeedback(HapticFeedback.NotificationType.Success);
            }
        }

        private void RemoveSelection()
        {
            foreach (int entity in _selectedFilter)
            {
                _hexagonPool.Get(entity).View.SetSelection(SelectionView.SelectionType.Disabled);
                _incomeViewPool.HideAll();
                _selectedPool.Del(entity);
            }
        }
    }
}