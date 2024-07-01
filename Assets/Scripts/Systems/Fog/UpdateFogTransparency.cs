using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateFogTransparency : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexPool;
        private EcsPool<Fog> _fogPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexPool = world.GetPool<Hexagon>();
            _fogPool = world.GetPool<Fog>();

            _filter = world.Filter<Hexagon>().Inc<FogChanged>().Inc<Fog>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Fog fog = ref _fogPool.Get(entity);

                ref Hexagon hex = ref _hexPool.Get(entity);
                hex.View.FogView.SetTransparency(CalcHealthLevel(fog));
            }
        }

        private float CalcHealthLevel(Fog fog)
        {
            float res = (float)fog.Current / (float)fog.Max * 100;

            return res;
        }
    }
}
