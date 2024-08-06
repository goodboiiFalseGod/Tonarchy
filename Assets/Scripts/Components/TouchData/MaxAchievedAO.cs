using System;
using Leopotam.EcsLite;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct MaxAchievedAO : ISavebleComponent
    {
        public float MaxAchievedAo;
        public int LastRecord;
        
        public string Serialize()
        {
            HeaderStruct headerStruct = new HeaderStruct
            {
                Name = nameof(MaxAchievedAO),
                Content = this
            };
            return JsonConvert.SerializeObject(headerStruct);
        }

        public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
        {
            EcsPool<MaxAchievedAO> fyreCurrencyPool = world.GetPool<MaxAchievedAO>();
            ref MaxAchievedAO fyreCurrency = ref fyreCurrencyPool.Add(entity);
            JObject jObject = (JObject)headerStruct.Content;
            fyreCurrency = jObject.ToObject<MaxAchievedAO>();
        }
    }
}