using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public abstract class PlacementRule : MonoBehaviour
    {
        [SerializeField] public bool Inverse;
        
        public abstract bool CanPlace(EcsWorld world, Vector2Int position);
    }
}