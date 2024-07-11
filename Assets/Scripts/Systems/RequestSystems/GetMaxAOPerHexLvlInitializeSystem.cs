using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class GetMaxAOPerHexLvlInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<AOLimitsPerHexLevelTable> _hexLevelTablePool;
        private EcsWorld _world;
        private Task<List<MaxAoPerHexLvlDTO>> _getTableTask;

        private bool _stop;
        
        private readonly BalanceRequests _balanceRequests;

        public GetMaxAOPerHexLvlInitializeSystem(BalanceRequests balanceRequests)
        {
            _balanceRequests = balanceRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _hexLevelTablePool = _world.GetPool<AOLimitsPerHexLevelTable>();

            _getTableTask = GetAOLimits().AsTask();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_getTableTask.IsCompleted || _stop)
            {
                return;
            }

            InitTable(_getTableTask.Result);
            _stop = true;
        }

        private void InitTable(List<MaxAoPerHexLvlDTO> stats)
        {
            int entity = _world.NewEntity();
            ref AOLimitsPerHexLevelTable heroStats = ref _hexLevelTablePool.Add(entity);
            heroStats.Value = stats;
        }

        private async UniTask<List<MaxAoPerHexLvlDTO>> GetAOLimits()
        {
            return await _balanceRequests.GetMaxAoPerHexLvl();
        }
    }
}
