using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class RaiseHexClearLevelSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Fog> _fogPool;
        private EcsPool<FogChanged> _fogChangedPool;
        private EcsPool<DirtyHexagonsComponent> _dirtyHexagonsComponentPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _dirtyHexagonsComponentFilter;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _fogPool = world.GetPool<Fog>();
            _fogChangedPool = world.GetPool<FogChanged>();
            _hexagonPool = world.GetPool<Hexagon>();

            _filter = world.Filter<Clicked>().Inc<Hexagon>().Inc<Fog>().End();
            
            _dirtyHexagonsComponentPool = world.GetPool<DirtyHexagonsComponent>();
            _dirtyHexagonsComponentFilter = world.Filter<DirtyHexagonsComponent>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach(int entity in _filter)
            {
                ref Fog fog = ref _fogPool.Get(entity);

                var previousHealth = fog.Current;

                fog.Current = Mathf.Clamp(fog.Current - 1, 0, fog.Max);

                if (previousHealth == fog.Current)
                {
                    continue;
                }
                
                ref Hexagon hexagon = ref _hexagonPool.Get(entity);
                
                foreach (int dirtyHexagonsEntity in _dirtyHexagonsComponentFilter)
                {
                    ref DirtyHexagonsComponent dirtyHexagonsComponent =
                        ref _dirtyHexagonsComponentPool.Get(dirtyHexagonsEntity);

                    HexagonDTO hexagonDto = hexagon.HexagonDto;
                    hexagonDto.RemainingClicks = fog.Current.ToString();
                    dirtyHexagonsComponent.UpdatedHexagons[hexagon.Id] = hexagonDto;
                    dirtyHexagonsComponent.LastChangeTime = 0;
                }
                
                _fogChangedPool.Add(entity);
            }
        }
    }
}
