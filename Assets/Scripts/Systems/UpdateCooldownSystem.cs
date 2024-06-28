using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class UpdateCooldownSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Cooldown> _cooldownPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cooldownPool = world.GetPool<Cooldown>();

            _filter = world.Filter<Cooldown>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Cooldown cooldown = ref _cooldownPool.Get(entity);

                cooldown.Current += UnityEngine.Time.deltaTime;
            }
        }
    }
}
