using System;
using Leopotam.EcsLite;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct MaxAchievedAO : ISerializableComponent
    {
        public float MaxAchievedAo;
        public int LastRecord;
        
        public string Serialize()
        {
            HeaderStruct headerStruct = new HeaderStruct
            {
                Name = nameof(MaxAchievedAO),
                Content = this
            };
            return JsonConvert.SerializeObject(headerStruct);
        }
    }
}