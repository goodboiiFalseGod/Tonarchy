using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
    public struct DeckItem : ISerializableComponent, IDeckItem
    {
        public HexagonPrefab HexagonPrefab { get; set; }
        public int Count { get; set; }
        public string Serialize()
        {
            if (HexagonPrefab == null)
            {
                return null;
            }
            
            var path = HexagonPrefab.name;

            var serializableStruct = new DeckItemSerializable
            {
                Count = this.Count,
                HexagonPrefabName = path
            };

            HeaderStruct headerStruct = new HeaderStruct
            {
                Name = nameof(DeckItemSerializable),
                Content = serializableStruct
            };
            
            return JsonConvert.SerializeObject(headerStruct);
        }
    }
    
    [Serializable]
    public struct DeckItemSerializable
    {
        public int Count;
        public string HexagonPrefabName;
    }
}