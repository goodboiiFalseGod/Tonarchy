using System.Collections.Generic;
using Authoring;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring.TestHexagon
{
    public class HexagonPrefab : MonoBehaviour
    {
        [SerializeField] private EntityAuthoring _entityAuthoring;
        [SerializeField] private PlacementChecker _placementChecker;
        [SerializeField] private AdjacencyCalculator _adjacencyCalculator;
        [SerializeField] private ApperanceCalculator _apperanceCalculator;
        [SerializeField] private Sprite _sprite;
        [SerializeField] private List<Sprite> _backgroundSprites;
        [SerializeField] private List<Sprite> _foregroundSprites;
        [SerializeField] private int _layer;
        
        public EntityAuthoring EntityAuthoring => _entityAuthoring;
        public PlacementChecker PlacementChecker => _placementChecker;
        public AdjacencyCalculator AdjacencyCalculator => _adjacencyCalculator;
        public ApperanceCalculator AppearanceCalculator => _apperanceCalculator;
        public Sprite Sprite => _sprite;
        public List<Sprite> BackgroundSprites => _backgroundSprites;
        public List<Sprite> ForegroundSprites => _foregroundSprites;
        
        public int Layer
        {
            get { return _layer * -2; }
        }
    }
}