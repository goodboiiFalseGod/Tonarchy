using Leopotam.EcsLite;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public abstract class ComponentAuthoringBase : MonoBehaviour
    {
        public abstract void Process(EcsWorld world, int entity);
    }
}