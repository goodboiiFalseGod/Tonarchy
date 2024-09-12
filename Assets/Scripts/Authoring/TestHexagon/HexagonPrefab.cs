using System;
using System.Collections.Generic;
using Authoring;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring.TestHexagon
{
    public class HexagonPrefab : MonoBehaviour
    {
        public bool IsRoot = false;
        
        private EntityAuthoring _entityAuthoring;
        private PlacementChecker _placementChecker;
        private AdjacencyCalculator _adjacencyCalculator;
        private ApperanceCalculator _apperanceCalculator;
        private MergeChecker _mergeChecker;
        public int InitialCount;

        [SerializeField]
        private Sprite _sprite;

        [SerializeField]
        private List<DecorationChance> _backgroundSprites;

        [SerializeField]
        private HexagonLayers _layer;

        public EntityAuthoring EntityAuthoring => _entityAuthoring;
        public PlacementChecker PlacementChecker => _placementChecker;
        public AdjacencyCalculator AdjacencyCalculator => _adjacencyCalculator;
        public ApperanceCalculator AppearanceCalculator => _apperanceCalculator;
        public MergeChecker MergeChecker => _mergeChecker;
        public Sprite Sprite
        {
            get => _sprite;
            set => _sprite = value;
        }
        public List<DecorationChance> BackgroundSprites => _backgroundSprites;
        public float DecorationAppearChance = 1f;
        public HexagonLayers HexagonLayer => _layer;
        
        public int Layer
        {
            get { return (int)_layer * -2; }
        }
        
        public enum  HexagonLayers
        {
            Ground = 0,
            Building = 2
        }

        public void Initialize(
            EntityAuthoring entityAuthoring,
            PlacementChecker placementChecker,
            AdjacencyCalculator adjacencyCalculator,
            ApperanceCalculator apperanceCalculator,
            MergeChecker mergeChecker
        )
        {
            _entityAuthoring = entityAuthoring;
            _placementChecker = placementChecker;
            _adjacencyCalculator = adjacencyCalculator;
            _apperanceCalculator = apperanceCalculator;
            _mergeChecker = mergeChecker;
        }
        
        [Serializable]
        public struct DecorationChance
        {
            public Sprite Decoration;
            public float Chance;
        }

        public List<Sprite> ConvertToDecorationChances;

        private void OnValidate()
        {
            if (ConvertToDecorationChances != null && ConvertToDecorationChances.Count != 0)
            {
                foreach (Sprite sprite in ConvertToDecorationChances)
                {
                    DecorationChance decorationChance = new DecorationChance();
                    decorationChance.Decoration = sprite;
                    decorationChance.Chance = 0.5f;

                    _backgroundSprites.Add(decorationChance);
                }
            }
            
            ConvertToDecorationChances.Clear();
        }
    }
}