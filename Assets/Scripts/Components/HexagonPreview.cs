using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
    public struct HexagonPreview
    {
        public HexagonPrefab Prefab;
        public HexagonView View;
        public Vector2Int Position;
        public BiomeType Type;
    }
}