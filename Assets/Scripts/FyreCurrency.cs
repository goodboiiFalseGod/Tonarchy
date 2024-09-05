using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame
{
    [Serializable]
    public struct FyreCurrency : ISerializableComponent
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
    }
}