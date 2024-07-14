using System.Collections.Generic;
using Tonarchy.MiniGame.Api.Http.DTO;

namespace Tonarchy.MiniGame.Components
{
    public struct DirtyHexagonsComponent
    {
        public Dictionary<string, HexagonDTO> UpdatedHexagons;
        public float LastChangeTime;
        public bool IsDirty;
    }
}