using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components.Infrastructure;

namespace Tonarchy.MiniGame.Components
{
    public struct ClaimItem : IDeckItem
    {
        public HexagonPrefab HexagonPrefab { get; set; }
        public int Count { get; set; }
    }
}