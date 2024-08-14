using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class PlacementChecker : MonoBehaviour
    {
        private PlacementRule[] _placementRules;

        public void Initialize()
        {
            _placementRules = GetComponentsInChildren<PlacementRule>();
        }
        
        public bool CanPlace(EcsWorld world, Vector2Int hexPosition)
        {
            bool canPlace = true;
            
            foreach (PlacementRule placementRule in _placementRules)
            {
                canPlace = placementRule.CanPlace(world, hexPosition);

                if (!canPlace)
                {
                    return canPlace;
                }
            }

            return canPlace;
        }
    }
}