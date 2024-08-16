using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class MergeChecker : MonoBehaviour
    {
        private MergeRule[] _placementRules;
        private HexagonPrefab _hexagonPrefab;

        public void Initialize(HexagonPrefab hexagonPrefab)
        {
            _placementRules = GetComponentsInChildren<MergeRule>();
            _hexagonPrefab = hexagonPrefab;
        }
        
        public HexagonPrefab CanPlace(EcsWorld world, Vector2Int hexPosition)
        {
            HexagonPrefab canPlace = null;

            if (_placementRules.Length == 0)
            {
                return null;
            }
            
            foreach (MergeRule placementRule in _placementRules)
            {
                canPlace = placementRule.CanPlace(world, _hexagonPrefab, hexPosition);

                if (canPlace != null)
                {
                    return canPlace;
                }
            }

            return canPlace;
        }
    }
}