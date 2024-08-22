using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class TextTagsComponent : ComponentAuthoringBase
    {
        [SerializeField]
        private List<string> _tags;

        public override void Process(EcsWorld world, int entity)
        {
            EcsPool<Tags> tagsPool = world.GetPool<Tags>();
            ref Tags tags = ref tagsPool.Add(entity);

            tags.TagList = _tags.ToList();
        }

        public void AddTag(string tag)
        {
            _tags ??= new List<string>();
            _tags.Add(tag);
        }
    }
}
