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
        
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Selected> _selectedPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _clickedFilter = world.Filter<Hexagon>().Inc<Clicked>().End();
            _heldFilter = world.Filter<Hexagon>().Inc<Held>().End();
            _selectedFilter = world.Filter<Hexagon>().Inc<Selected>().End();
            
            _hexagonPool = world.GetPool<Hexagon>();
            _selectedPool = world.GetPool<Selected>();
        }

        public void Run(IEcsSystems systems)
        {
            if (_clickedFilter.GetEntitiesCount() < 1 && _heldFilter.GetEntitiesCount() < 1)
            {
                return;
            }

            foreach (int clickedHexagon in _clickedFilter)
            {
                if (_selectedPool.Has(clickedHexagon))
                {
                    RemoveSelection();
                    return;
                }
            }
            
            RemoveSelection();
            AddSelection();
        }

        private void AddSelection()
        {
            foreach (int entity in _clickedFilter)
            {
                _hexagonPool.Get(entity).View.SetSelection(SelectionView.SelectionType.Green);
                _selectedPool.Add(entity);
            }
            foreach (int entity in _heldFilter)
            {
                _hexagonPool.Get(entity).View.SetSelection(SelectionView.SelectionType.Green);
                _selectedPool.Add(entity);
            }
        }

        private void RemoveSelection()
        {
            foreach (int entity in _selectedFilter)
            {
                _hexagonPool.Get(entity).View.SetSelection(SelectionView.SelectionType.Disabled);
                _selectedPool.Del(entity);
            }
        }
    }
}