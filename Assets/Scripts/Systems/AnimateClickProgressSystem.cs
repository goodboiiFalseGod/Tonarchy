using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class AnimateClickProgressSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Fog> _fogPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _fogPool = world.GetPool<Fog>();

            _filter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Fog>().Inc<FogChanged>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref Fog fog = ref _fogPool.Get(entity);

                //if (fog.Current <= 0) continue;

                hex.View.HealthTextView.ShowHealth(0.5f, Mathf.Ceil(fog.Max - fog.Current), fog.Max);
            }
        }
    }
}
