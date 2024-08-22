using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    [Serializable]
    public struct TagIncomePair
    {
        public GameObject Tag;
        public float AdditionalIncome;
    }
    [Serializable]
    public struct TextTagIncomePair
    {
        public string Tag;
        public float AdditionalIncome;
    }
}