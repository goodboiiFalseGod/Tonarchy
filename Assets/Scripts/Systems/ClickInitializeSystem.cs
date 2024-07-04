using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class ClickInitializeSystem : IEcsInitSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Clicked> _clickedPool;
        private EcsPool<Held> _heldPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _clickedPool = world.GetPool<Clicked>();
            _heldPool = world.GetPool<Held>();

            _filter = world.Filter<Hexagon>().End();

            foreach(int hexEntity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(hexEntity);

                hex.View.Clicked += () =>
                {
                    _clickedPool.Add(hexEntity);
                };

                hex.View.Held += () =>
                {
                    _heldPool.Add(hexEntity);
                };
            }
        }
    }
}
