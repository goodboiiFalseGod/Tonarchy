using Leopotam.EcsLite;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class EntityAuthoring : MonoBehaviour
    {
        private ComponentAuthoringBase[] ComponentsAuthoring;

        public void Initialize()
        {
            ComponentsAuthoring = GetComponentsInChildren<ComponentAuthoringBase>();
        }

        public virtual int CreateEntity(EcsWorld world)
        {
            int entity = world.NewEntity();

            foreach (ComponentAuthoringBase componentAuthoring in ComponentsAuthoring)
            {
                componentAuthoring.Process(world, entity);
            }

            return entity;
        }
        
        public virtual void InitializeEntity(int entity ,EcsWorld world)
        {
            foreach (ComponentAuthoringBase componentAuthoring in ComponentsAuthoring)
            {
                componentAuthoring.Process(world, entity);
            }
        }
    }
}