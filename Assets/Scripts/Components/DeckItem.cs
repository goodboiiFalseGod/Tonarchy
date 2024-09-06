using System;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components.Infrastructure;

namespace Tonarchy.MiniGame.Components
{
    public struct DeckItem : ISerializableComponent, IDeckItem
    {
        public HexagonPrefab HexagonPrefab { get; set; }
        public int Count { get; set; }
        public JObject Serialize()
        {
            string path = HexagonPrefab.name;
            
            DeckItemSerializable serializableStruct = new DeckItemSerializable
            {
                Count = this.Count,
                HexagonPrefabName = path
            };

            return JObject.FromObject(serializableStruct);
        }
    }
    
    [Serializable]
    public struct DeckItemSerializable
    {
        public int Count;
        public string HexagonPrefabName;
    }
}