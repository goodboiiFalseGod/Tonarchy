using System.Collections.Generic;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;

namespace Tonarchy.MiniGame
{
    public class HexagonPrefabsInitializer : MonoBehaviour
    {
        [SerializeField] private List<HexagonPrefab> _hexagonPrefabs;

        public List<HexagonPrefab> HexagonPrefabs => _hexagonPrefabs;
    }
}