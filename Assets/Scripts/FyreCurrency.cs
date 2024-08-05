using System;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Components;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tonarchy.MiniGame
{
    [Serializable]
    public struct FyreCurrency : ISavebleComponent
    {
        public int Currency;
        public DateTime NextIncomeTime;
        public string GetJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}