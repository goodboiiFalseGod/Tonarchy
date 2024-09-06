using System;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct MaxAchievedAO : ISerializableComponent
    {
        public float MaxAchievedAo;
        public int LastRecord;
        public JObject Serialize() => JObject.FromObject(this);
    }
}