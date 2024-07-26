using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public abstract class PlacementRule : MonoBehaviour
    {
        public abstract bool CanPlace(EcsWorld world, Vector2Int position);
    }
}