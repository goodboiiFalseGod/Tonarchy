using System;
using Authoring;
using Tonarchy.MiniGame.Constants;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct SerializableHexagon
    {
        public string Id;
        public Vector2Int Position;
        public BiomeType Type;
        public AppearanceModifier AppearanceModifier;
        public string HexagonPrefabName;
    }
}