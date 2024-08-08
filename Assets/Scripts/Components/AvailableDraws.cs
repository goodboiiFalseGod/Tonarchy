using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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
            EcsPool<AvailableDraws> fyreCurrencyPool = world.GetPool<AvailableDraws>();
            ref AvailableDraws fyreCurrency = ref fyreCurrencyPool.Add(entity);
            JObject jObject = (JObject)headerStruct.Content;
            fyreCurrency = jObject.ToObject<AvailableDraws>();
        }
    }
}