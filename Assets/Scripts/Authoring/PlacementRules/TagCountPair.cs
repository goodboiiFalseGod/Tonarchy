using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    [Serializable]
    public struct TagCountPair
    {
        public GameObject Tag;
        public int Count;
    }
    
    [Serializable]
    public struct TextTagCountPair
    {
        public string Tag;
        public int Count;
    }
}