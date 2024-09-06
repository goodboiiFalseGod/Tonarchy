using System;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct HexagonIncome : ISerializableComponent
    {
        public float IncomeValue;
        public bool FyreIncome;
        public JObject Serialize() => JObject.FromObject(this);
    }
}