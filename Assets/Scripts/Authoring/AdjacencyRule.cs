using System.Collections.Generic;
using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring.TestHexagon
{
    public abstract class AdjacencyRule : MonoBehaviour
    {
        public abstract float CalculateAdditionalIncome(EcsWorld world, Vector2Int position);
        public abstract Dictionary<Vector2Int, float> CalculateIncomeSources(EcsWorld world, Vector2Int position);
    }
}