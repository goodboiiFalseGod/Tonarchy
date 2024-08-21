using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class MergeRuleWithSelf : MergeRule
    {
        [SerializeField]
        private HexagonPrefab _upgradedHexagon;
        public HexagonPrefab UpgradedHexagon
        {
            get => _upgradedHexagon;
            set => _upgradedHexagon = value;
        }
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;

        public override HexagonPrefab CanPlace(
            EcsWorld world,
            HexagonPrefab hexagonPrefab,
            Vector2Int position
        )
        {
            EcsPool<HexagonPrefabsList> hexagonPrefabsListPool =
                world.GetPool<HexagonPrefabsList>();
            EcsFilter hexagonPrefabsListFilter = world.Filter<HexagonPrefabsList>().End();
            foreach (int hexagonPrefabsListEntity in hexagonPrefabsListFilter)
            {
                ref HexagonPrefabsList hexagonPrefabsList = ref hexagonPrefabsListPool.Get(
                    hexagonPrefabsListEntity
                );

                if (hexagonPrefabsList.Prefabs.Contains(_upgradedHexagon))
                {
                    break;
                }

                foreach (HexagonPrefab hexPrefab in hexagonPrefabsList.Prefabs)
                {
                    if (_upgradedHexagon.name == hexPrefab.name)
                    {
                        _upgradedHexagon = hexPrefab;
                    }
                }
            }

            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            Dictionary<Vector2Int, List<int>> _occupiedPositions =
                new Dictionary<Vector2Int, List<int>>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!_occupiedPositions.ContainsKey(hexagon.Position))
                {
                    _occupiedPositions[hexagon.Position] = new List<int>();
                }
                _occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }

            if (_occupiedPositions.ContainsKey(position))
            {
                foreach (int hexEntity in _occupiedPositions[position])
                {
                    ref Hexagon hexagon = ref _hexagonPool.Get(hexEntity);

                    if (hexagonPrefab == hexagon.HexagonPrefab)
                    {
                        return _upgradedHexagon;
                    }
                }
            }

            return null;
        }
    }
}
