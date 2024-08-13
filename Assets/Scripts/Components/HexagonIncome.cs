using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct HexagonIncome : ISavebleComponent
    {
        public float IncomeValue;
        public bool FyreIncome;

        public string Serialize()
        {
            HeaderStruct headerStruct = new HeaderStruct
            {
                Name = nameof(HexagonIncome),
                Content = this
            };
            return JsonConvert.SerializeObject(headerStruct);
        }

        public static void Deserialize(HeaderStruct headerStruct, EcsWorld world, int entity)
        {
            EcsPool<HexagonIncome> fyreCurrencyPool = world.GetPool<HexagonIncome>();
            ref HexagonIncome fyreCurrency = ref fyreCurrencyPool.Add(entity);
            JObject jObject = (JObject)headerStruct.Content;
            fyreCurrency = jObject.ToObject<HexagonIncome>();
        }
    }
}