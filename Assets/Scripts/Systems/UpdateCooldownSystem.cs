using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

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
                cooldown.Current = Mathf.Clamp(cooldown.Current, 0, cooldown.Max);      
            }
        }
    }
}
