using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class TagsComponent : ComponentAuthoringBase
    {
        [SerializeField] private List<GameObject> _tagsGameObjects;
        
        public override void Process(EcsWorld world, int entity)
        {
            EcsPool<Tags> tagsPool = world.GetPool<Tags>();
            ref Tags tags = ref tagsPool.Add(entity);

            tags.TagList = _tagsGameObjects.Select(tagGO => tagGO.name).ToList();
            
            tags.TagList.Add(gameObject.name);
        }
    }
}