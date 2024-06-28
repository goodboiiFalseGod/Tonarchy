using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateFogTransparency : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexPool;
        private EcsPool<Health> _healthPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexPool = world.GetPool<Hexagon>();
            _healthPool = world.GetPool<Health>();

            _filter = world.Filter<Hexagon>().Inc<HealthChanged>().Inc<Health>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Health health = ref _healthPool.Get(entity);

                ref Hexagon hex = ref _hexPool.Get(entity);
                hex.View.FogView.SetTransparency(CalcHealthLevel(health));
            }
        }

        private float CalcHealthLevel(Health health)
        {
            float res = health.Current / health.Max * 100;

            return res;
        }
    }
}
