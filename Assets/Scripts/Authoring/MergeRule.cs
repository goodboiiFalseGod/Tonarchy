using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public abstract class MergeRule : MonoBehaviour
    {
        public abstract HexagonPrefab CanPlace(EcsWorld world, HexagonPrefab hexagonPrefab, Vector2Int position);
    }
}