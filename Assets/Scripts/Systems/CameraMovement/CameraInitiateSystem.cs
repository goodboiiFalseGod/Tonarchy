using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class CameraInitiateSystem : IEcsInitSystem
    {
        private EcsPool<CameraComponent> _cameraPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _cameraPool = world.GetPool<CameraComponent>();

            int entity = world.NewEntity();

            _cameraPool.Add(entity);
            
            ref var camera = ref _cameraPool.Get(entity);
            camera.Init(UnityEngine.Camera.main);
        }
    }
}