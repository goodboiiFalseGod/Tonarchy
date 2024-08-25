using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayIncomeSourcesSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsFilter _hexagonPreviewFilter;

        private IncomeViewPool _incomeViewPool;

        public DisplayIncomeSourcesSystem(IncomeViewPool incomeViewPool)
        {
            _incomeViewPool = incomeViewPool;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPreviewPool = world.GetPool<HexagonPreview>();
            _hexagonPreviewFilter = world.Filter<HexagonPreview>().Inc<Clicked>().End();

        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexagonPreviewEntity in _hexagonPreviewFilter)
            {
                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(hexagonPreviewEntity);

                var incomes = hexagonPreview.Prefab.AdjacencyCalculator;

                Dictionary<Vector2Int, float> result =
                    incomes.CalculateIncomeSources(systems.GetWorld(), hexagonPreview.Position);
                
                _incomeViewPool.ShowIncomeSources(hexagonPreview.Position, result, hexagonPreview.Fyre);
            }
        }

    }
}