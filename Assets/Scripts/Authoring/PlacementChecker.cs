using System.Collections.Generic;
using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class PlacementChecker : MonoBehaviour
    {
        [SerializeField] private PlacementRule[] _placementRules;

        private void OnValidate()
        {
            _placementRules = GetComponents<PlacementRule>();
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