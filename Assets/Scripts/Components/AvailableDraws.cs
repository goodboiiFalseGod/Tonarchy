using System;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct AvailableDraws : ISerializableComponent
    {
        public int AvaialbleDraw;
        public DateTime NextIncomeTime;
        
        public JObject Serialize() => JObject.FromObject(this, JsonHelperSingleton.Instance.JsonSerializer);
    }
}