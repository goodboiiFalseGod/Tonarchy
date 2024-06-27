using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class HexSelectionOnClickSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _clickedFilter;
        private EcsFilter _selectedFilter;
        
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Selected> _selectedPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _clickedFilter = world.Filter<Hexagon>().Inc<Clicked>().End();
            _selectedFilter = world.Filter<Hexagon>().Inc<Selected>().End();
            
            _hexagonPool = world.GetPool<Hexagon>();
            _selectedPool = world.GetPool<Selected>();
        }

        public void Run(IEcsSystems systems)
        {
            if (_clickedFilter.GetEntitiesCount() < 1) return;
            RemoveSelection();
            AddSelection();
        }

        private void AddSelection()
        {
            foreach (int entity in _clickedFilter)
            {
                _hexagonPool.Get(entity).View.SetSelection(true);
                _selectedPool.Add(entity);
            }
        }

        private void RemoveSelection()
        {
            foreach (int entity in _selectedFilter)
            {
                _hexagonPool.Get(entity).View.SetSelection(false);
                _selectedPool.Del(entity);
            }
        }
    }
}