using System.Collections.Generic;
using Authoring;
using Tonarchy.MiniGame.Authoring;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;

namespace Tonarchy.MiniGame
{
    public class HexagonPrefabsInitializer : MonoBehaviour
    {
        [SerializeField] private List<HexagonPrefab> _hexagonPrefabs;
        
        public List<HexagonPrefab> HexagonPrefabs => InitializePrefabs();

        private List<HexagonPrefab> InitializePrefabs()
        {
            List<HexagonPrefab> result = new List<HexagonPrefab>();
            
            foreach (HexagonPrefab hexagonPrefab in _hexagonPrefabs)
            {
                HexagonPrefab instance = Instantiate(hexagonPrefab, transform);

                instance.name = hexagonPrefab.name;
                
                EntityAuthoring authoringComponent = instance.gameObject.AddComponent<EntityAuthoring>();
                authoringComponent.Initialize();
                PlacementChecker placementChecker = instance.gameObject.AddComponent<PlacementChecker>();
                placementChecker.Initialize();
                AdjacencyCalculator adjacencyCalculator = instance.gameObject.AddComponent<AdjacencyCalculator>();
                adjacencyCalculator.Initialize();
                ApperanceCalculator apperanceCalculator = instance.gameObject.AddComponent<ApperanceCalculator>();
                apperanceCalculator.Initialize();
                MergeChecker mergeChecker = instance.gameObject.AddComponent<MergeChecker>();
                mergeChecker.Initialize(instance);
                
                instance.Initialize(authoringComponent, placementChecker, adjacencyCalculator, apperanceCalculator, mergeChecker);
                
                result.Add(instance);
            }

            return result;
        }
        
        private void OnValidate()
        {
            _hexagonPrefabs.RemoveAll(hexagon => hexagon.IsRoot);
        }
    }
}