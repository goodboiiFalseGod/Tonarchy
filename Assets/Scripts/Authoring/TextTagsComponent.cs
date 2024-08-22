using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class TextTagsComponent : ComponentAuthoringBase
    {
        [SerializeField] private string[] _tags;
        
        public override void Process(EcsWorld world, int entity)
        {
            EcsPool<Tags> tagsPool = world.GetPool<Tags>();
            ref Tags tags = ref tagsPool.Add(entity);

            tags.TagList = _tags.ToList();
        }
    }
}