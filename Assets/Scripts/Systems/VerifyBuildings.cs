using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class VerifyBuildings : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;
        private EcsFilter _newHexagonFilter;
        private EcsPool<Delete> _deletePool;
        private EcsPool<Tags> _tagsPool;
        private EcsWorld _world;
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _hexagonPool = _world.GetPool<Hexagon>();
            _deletePool = _world.GetPool<Delete>();
            _tagsPool = _world.GetPool<Tags>();

            _hexagonFilter = _world.Filter<Hexagon>().Inc<Tags>().Exc<New>().End();
            _newHexagonFilter = _world.Filter<Hexagon>().Inc<Tags>().Inc<New>().End();
        }

        public void Run(IEcsSystems systems)
        {
            Merge();
        }

        private void Merge()
        {
            foreach (int newHexagonEntity in _newHexagonFilter)
            {
                ref Hexagon newHexagon = ref _hexagonPool.Get(newHexagonEntity);
                ref Tags newTags = ref _tagsPool.Get(newHexagonEntity);

                if (newTags.TagList.Contains("Buildings"))
                {
                    foreach (int hexagonEntity in _hexagonFilter)
                    {
                        ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                        if (newHexagon.Position == hexagon.Position)
                        {
                            ref Tags tags = ref _tagsPool.Get(hexagonEntity);

                            if (tags.TagList.Contains("Buildings"))
                            {
                                _deletePool.Add(hexagonEntity);
                            }
                        }
                    }
                }
            }
        }
    }
}