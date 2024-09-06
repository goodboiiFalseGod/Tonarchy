using System;
using Newtonsoft.Json.Linq;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame
{
    [Serializable]
    public struct FyreCurrency : ISerializableComponent
    {
        public int Currency;
        public DateTime NextIncomeTime;
        public JObject Serialize() => JObject.FromObject(this, JsonHelperSingleton.Instance.JsonSerializer);
    }
}