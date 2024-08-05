using System;
using UnityEngine;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct MaxAchievedAO : ISavebleComponent
    {
        public float MaxAchievedAo;
        public int LastRecord;
        
        public string GetJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}