using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
    public abstract class HexagonScrollbarBase : MonoBehaviour
    {
        [SerializeField] protected GameObject _content;
        [SerializeField] protected HexagonBarElement _hexagonBarElementPrefab;

        public abstract void Initialize(EcsWorld world);
    }
}