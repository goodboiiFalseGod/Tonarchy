using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct AOIncome : ISavebleComponent
    {
        public float IncomeValue;

        public string Serialize()
        {
            HeaderStruct headerStruct = new HeaderStruct
            {
                Name = nameof(AOIncome),
                Content = this
            };
            return JsonConvert.SerializeObject(headerStruct);
        }

        public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
        {
            EcsPool<AOIncome> fyreCurrencyPool = world.GetPool<AOIncome>();
            ref AOIncome fyreCurrency = ref fyreCurrencyPool.Add(entity);
            JObject jObject = (JObject)headerStruct.Content;
            fyreCurrency = jObject.ToObject<AOIncome>();
        }
    }
}