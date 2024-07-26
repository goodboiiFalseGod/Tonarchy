using UnityEngine;

namespace Tonarchy.MiniGame.Authoring.TestHexagon
{
    public class HexagonPrefab : MonoBehaviour
    {
        [SerializeField] private EntityAuthoring _entityAuthoring;
        [SerializeField] private PlacementChecker _placementChecker;
        [SerializeField] private AdjacencyCalculator _adjacencyCalculator;
        [SerializeField] private Sprite _sprite;
        
        public EntityAuthoring EntityAuthoring => _entityAuthoring;
        public PlacementChecker PlacementChecker => _placementChecker;
        public AdjacencyCalculator AdjacencyCalculator => _adjacencyCalculator;
        public Sprite Sprite => _sprite;
    }
}