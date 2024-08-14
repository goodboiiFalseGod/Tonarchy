using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct AvailableDraws : ISavebleComponent
    {
        public int AvaialbleDraw;
        public DateTime NextIncomeTime;
        
        public string Serialize()
        {
            HeaderStruct headerStruct = new HeaderStruct
            {
                Name = nameof(AvailableDraws),
                Content = this
            };
            return JsonConvert.SerializeObject(headerStruct);
        }

        public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
        {
            EcsPool<AvailableDraws> availableDrawsPool = world.GetPool<AvailableDraws>();
            ref AvailableDraws availableDraws = ref availableDrawsPool.Add(entity);
            JObject jObject = (JObject)headerStruct.Content;
            availableDraws = jObject.ToObject<AvailableDraws>();
        }
    }
}