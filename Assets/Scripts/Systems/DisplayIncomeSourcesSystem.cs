using System.Collections.Generic;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;
using Drawing;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayIncomeSourcesSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Tags> _tagsPool;
        private EcsFilter _hexagonPreviewFilter;
        private EcsFilter _hexagonFilter;
        private EcsFilter _hexagonPreviewUnselectedFilter;
        private readonly MapConfig _mapConfig;

        public DisplayIncomeSourcesSystem(MapConfig mapConfig)
        {
            _mapConfig = mapConfig;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPreviewPool = world.GetPool<HexagonPreview>();
            _hexagonPool = world.GetPool<Hexagon>();
            _tagsPool = world.GetPool<Tags>();
            _hexagonFilter = world.Filter<Hexagon>().Exc<Service>().End();
            _hexagonPreviewFilter = world.Filter<HexagonPreview>().Inc<Selected>().End();
            _hexagonPreviewUnselectedFilter = world.Filter<HexagonPreview>().Exc<Selected>().End();

        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexagonPreviewEntity in _hexagonPreviewFilter)
            {
                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(hexagonPreviewEntity);

                var incomes = hexagonPreview.Prefab.AdjacencyCalculator;

                Dictionary<Vector2Int, float> result = incomes.CalculateIncomeSources(systems.GetWorld(), hexagonPreview.Position);
                
                hexagonPreview.View.DrawIncomeOneFrame(hexagonPreview.Position, result, _mapConfig);

                if (result.ContainsKey(hexagonPreview.Position))
                {
                    hexagonPreview.View.DrawIncome(result[hexagonPreview.Position], hexagonPreview.Fyre);
                }

                foreach (int hexagonEntity in _hexagonFilter)
                {
                    ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                    foreach (var pair in result)
                    {
                        if (pair.Key == hexagon.Position)
                        {
                            hexagon.View.DrawIncome(pair.Value, hexagonPreview.Fyre);
                        }
                    }
                }
            }

            foreach (int hexagonPreviewEntity in _hexagonPreviewUnselectedFilter)
            {
                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(hexagonPreviewEntity);
                
                hexagonPreview.View.DrawIncome(0f, hexagonPreview.Fyre);
            }
            
            if (_hexagonPreviewFilter.GetEntitiesCount() == 0f)
            {
                foreach (int hexagonEntity in _hexagonFilter)
                {
                    ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                    hexagon.View.DrawIncome(0, false);
                }
            }
        }

    }
}