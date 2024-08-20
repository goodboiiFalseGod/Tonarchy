using System.Collections.Generic;
using Authoring;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring.TestHexagon
{
    public class HexagonPrefab : MonoBehaviour
    {
        private EntityAuthoring _entityAuthoring;
        private PlacementChecker _placementChecker;
        private AdjacencyCalculator _adjacencyCalculator;
        private ApperanceCalculator _apperanceCalculator;
        private MergeChecker _mergeChecker;
        public int InitialCount;

        [SerializeField]
        private Sprite _sprite;

        [SerializeField]
        private List<Sprite> _backgroundSprites;

        [SerializeField]
        private List<Sprite> _foregroundSprites;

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
        public List<Sprite> BackgroundSprites => _backgroundSprites;
        public List<Sprite> ForegroundSprites => _foregroundSprites;
        public HexagonLayers HexagonLayer => _layer;
        
        public int Layer
        {
            get { return (int)_layer * -2; }
        }
        
        public enum  HexagonLayers
        {
            Ground = 0,
            Building = 1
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
    }
}