using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame
{
    [Serializable]
    public struct FyreCurrency : ISavebleComponent
    {
        public int Currency;
        public DateTime NextIncomeTime;
        public string Serialize()
        {
            HeaderStruct headerStruct = new HeaderStruct
            {
                Name = nameof(FyreCurrency),
                Content = this
            };
            return JsonConvert.SerializeObject(headerStruct);
        }

        public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
        {
            EcsPool<FyreCurrency> fyreCurrencyPool = world.GetPool<FyreCurrency>();
            ref FyreCurrency fyreCurrency = ref fyreCurrencyPool.Add(entity);
            JObject jObject = (JObject)headerStruct.Content;
            fyreCurrency = jObject.ToObject<FyreCurrency>();
        }
    }
}