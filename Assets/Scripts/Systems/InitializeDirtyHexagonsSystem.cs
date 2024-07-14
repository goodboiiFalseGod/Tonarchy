using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class InitializeDirtyHexagonsSystem : IEcsInitSystem
    {
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonPool;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _dirtyHexagonPool = world.GetPool<DirtyHexagonsComponent>();

            int entity = world.NewEntity();

            ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexagonPool.Add(entity);
            dirtyHexagonsComponent.IsDirty = false;
            dirtyHexagonsComponent.LastChangeTime = 0;
            dirtyHexagonsComponent.UpdatedHexagons = new Dictionary<string, HexagonDTO>();
        }
    }
}