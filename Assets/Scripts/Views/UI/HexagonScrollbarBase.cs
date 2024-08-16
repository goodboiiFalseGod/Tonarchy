using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public abstract class HexagonScrollbarBase : MonoBehaviour
    {
        public Dictionary<HexagonPrefab, HexagonBarElement> Elements => _instances;
        
        [SerializeField] protected GameObject _content;
        [SerializeField] protected HexagonBarElement _hexagonBarElementPrefab;
        
        protected Dictionary<HexagonPrefab, HexagonBarElement> _instances;

        public abstract void Initialize(EcsWorld world);
    }
}