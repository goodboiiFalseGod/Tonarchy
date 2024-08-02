using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class SpawnNewHexagon : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsPool<New> _newPool;
        
        private EcsFilter _selectedClickedFilter;

        private EcsWorld _world;
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _hexagonPool = _world.GetPool<Hexagon>();
            _hexagonPreviewPool = _world.GetPool<HexagonPreview>();
            _newPool = _world.GetPool<New>();
            
            _selectedClickedFilter = _world.Filter<HexagonPreview>().Inc<Selected>().Inc<Clicked>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int selClickedEntity in _selectedClickedFilter)
            {
                int newHexagonEntity = _world.NewEntity();
                ref Hexagon hexagon = ref _hexagonPool.Add(newHexagonEntity);
                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(selClickedEntity);
                _newPool.Add(newHexagonEntity);

                hexagonPreview.Prefab.EntityAuthoring.InitializeEntity(newHexagonEntity, _world);
                hexagon.AdjacencyCalculator = hexagonPreview.Prefab.AdjacencyCalculator;
                hexagon.AppearanceCalculator = hexagonPreview.Prefab.AppearanceCalculator;
                hexagon.HexagonPrefab = hexagonPreview.Prefab;
                hexagon.Position = hexagonPreview.Position;
                hexagon.View = hexagonPreview.View;
                hexagon.Id = Guid.NewGuid().ToString();
                hexagon.View.HoldAvailable = true;
                
                hexagon.View.ClearOnClick();
                hexagon.View.SetTransparency(1f);
                hexagon.View.SetSelection(false);

                _hexagonPreviewPool.Del(selClickedEntity);
            }
        }
    }
}