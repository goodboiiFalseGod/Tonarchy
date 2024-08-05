using System;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Authoring.TestHexagon;

namespace Tonarchy.MiniGame.Components
{
    public struct DeckItem : ISavebleComponent
    {
        public HexagonPrefab HexagonPrefab;
        public int Count;
        public string GetJson()
        {
            string path = HexagonPrefab.name;

            var serializableStruct = new DeckItemSerializable
            {
                Count = this.Count,
                HexagonPrefabName = path
            };
            
            return JsonConvert.SerializeObject(serializableStruct);
        }
    }
    
    [Serializable]
    public struct DeckItemSerializable
    {
        public int Count;
        public string HexagonPrefabName;
    }
}