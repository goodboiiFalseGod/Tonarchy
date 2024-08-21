using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
    public struct DeckItem : ISavebleComponent, IDeckItem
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

        public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
        {
            JObject jObject = (JObject)headerStruct.Content;
            DeckItemSerializable deckItemSerializable = jObject.ToObject<DeckItemSerializable>();

            if (deckItemSerializable.HexagonPrefabName == null)
            {
                return;
            }
                
            EcsPool<DeckItemSerializable> fyreCurrencyPool = world.GetPool<DeckItemSerializable>();
            ref DeckItemSerializable fyreCurrency = ref fyreCurrencyPool.Add(entity);

            fyreCurrency = deckItemSerializable;
        }
    }
    
    [Serializable]
    public struct DeckItemSerializable
    {
        public int Count;
        public string HexagonPrefabName;
    }
}