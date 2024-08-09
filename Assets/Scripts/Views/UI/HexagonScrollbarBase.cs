using System.Collections.Generic;
using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public abstract class HexagonScrollbarBase : MonoBehaviour
    {
        public List<HexagonBarElement> Elements => _instances;
        
        [SerializeField] protected GameObject _content;
        [SerializeField] protected HexagonBarElement _hexagonBarElementPrefab;
        
        protected List<HexagonBarElement> _instances;

        public abstract void Initialize(EcsWorld world);
    }
}