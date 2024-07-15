using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class SendHexagonsUpdatesSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonPool;
        private EcsFilter _dirtyHexagonFilter;

        private readonly IMapService _mapService;

        public SendHexagonsUpdatesSystem(IMapService mapService)
        {
            _mapService = mapService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _dirtyHexagonPool = world.GetPool<DirtyHexagonsComponent>();
            _dirtyHexagonFilter = world.Filter<DirtyHexagonsComponent>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int dirtyHexEntity in _dirtyHexagonFilter)
            {
                ref DirtyHexagonsComponent dirtyHexagonsComponent = ref _dirtyHexagonPool.Get(dirtyHexEntity);

                if (dirtyHexagonsComponent.IsDirty)
                {
                    dirtyHexagonsComponent.IsDirty = false;
                    dirtyHexagonsComponent.LastChangeTime = 0;
                    continue;
                }

                dirtyHexagonsComponent.LastChangeTime += Time.deltaTime;

                if (dirtyHexagonsComponent.LastChangeTime < 1f) continue;
                
                if (dirtyHexagonsComponent.UpdatedHexagons.Count > 1)
                {
                    _mapService.Update(dirtyHexagonsComponent.UpdatedHexagons.Values.ToArray());
                }

                dirtyHexagonsComponent.UpdatedHexagons.Clear();
                dirtyHexagonsComponent.LastChangeTime = 0;
            }
        }
    }
}