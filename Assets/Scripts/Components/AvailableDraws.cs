using System;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct AvailableDraws : ISerializableComponent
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
    }
}