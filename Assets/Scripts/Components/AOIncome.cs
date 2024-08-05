using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tonarchy.MiniGame.Components
{
    [Serializable]
    public struct AOIncome : ISavebleComponent
    {
        public float IncomeValue;

        public string GetJson()
        {
            return JsonUtility.ToJson(this);
        }
    }
}