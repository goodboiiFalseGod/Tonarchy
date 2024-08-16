using System.Linq;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class DeleteMakedHexagons : IEcsInitSystem, IEcsRunSystem
    {
        private readonly HexagonScrollbar _hexagonScrollbar;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<GridUpdated> _gridUpdatedPool;
        private EcsPool<Tags> _tagsPool;
        private EcsFilter _heldHexagonFilter;
        private EcsFilter _deleteHexagonFilter;
        private EcsWorld _world;

        public DeleteMakedHexagons(HexagonScrollbar hexagonScrollbar)
        {
            _hexagonScrollbar = hexagonScrollbar;
        }
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _tagsPool = _world.GetPool<Tags>();
            _hexagonPool = _world.GetPool<Hexagon>();
            _gridUpdatedPool = _world.GetPool<GridUpdated>();
            _heldHexagonFilter = _world.Filter<Hexagon>().Inc<Held>().End();
            _deleteHexagonFilter = _world.Filter<Hexagon>().Inc<Delete>().End();
        }

        public void Run(IEcsSystems systems)
        {
            Delete(_heldHexagonFilter, true);
            Delete(_deleteHexagonFilter, false);
        }

        private void Delete(EcsFilter filter, bool cahsback)
        {
            foreach (int heldHexagonEntity in filter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(heldHexagonEntity);
            
                hexagon.View.DestroySelf();

                if (cahsback)
                {
                    DeckManipulations<DeckItem>.AddToDeck(_world, hexagon.HexagonPrefab, 1);

                    ref Tags tags = ref _tagsPool.Get(heldHexagonEntity);
                    if (tags.TagList.Contains("Buildings"))
                    {
                        _hexagonScrollbar.SetSelection(hexagon.HexagonPrefab);
                    }
                }

                int newEntity = _world.NewEntity();
                _gridUpdatedPool.Add(newEntity);
                
                _world.DelEntity(heldHexagonEntity);
            }
        }
    }
}