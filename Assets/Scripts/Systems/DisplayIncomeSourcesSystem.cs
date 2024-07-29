using System.Collections.Generic;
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
        private EcsFilter _hexagonPreviewFilter;
        private readonly MapConfig _mapConfig;

        public DisplayIncomeSourcesSystem(MapConfig mapConfig)
        {
            _mapConfig = mapConfig;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPreviewPool = world.GetPool<HexagonPreview>();
            _hexagonPreviewFilter = world.Filter<HexagonPreview>().Inc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexagonEntity in _hexagonPreviewFilter)
            {
                ref HexagonPreview hexagon = ref _hexagonPreviewPool.Get(hexagonEntity);

                var incomes = hexagon.Prefab.AdjacencyCalculator;

                Dictionary<Vector2Int, float> result = incomes.CalculateIncomeSources(systems.GetWorld(), hexagon.Position);
                
                foreach (var entry in result)
                {
                    using (Draw.ingame.xy.WithLineWidth(5)) 
                    {
                        Draw.ingame.xy.Line(LogicalToReal(hexagon.Position), LogicalToReal(entry.Key), Color.red);
                    }
                }
            }
        }
        
        public Vector2 LogicalToReal(Vector2Int logicalCoord)
        {
            Vector2 result = new Vector2(logicalCoord.x * _mapConfig.OffsetX, logicalCoord.y * _mapConfig.OffsetY);

            result += new Vector2(0, _mapConfig.OffsetY * 1.5f);

            return result;
        }
    }
}