using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class GetFilthCooldownSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<FogCooldownTable> _fogCooldownTablePool;
        private EcsWorld _world;
        private Task<List<FilthCooldownDTO>> _getTableTask;

        private bool _stop;
        
        private readonly BalanceRequests _balanceRequests;

        public GetFilthCooldownSystem(BalanceRequests balanceRequests)
        {
            _balanceRequests = balanceRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _fogCooldownTablePool = _world.GetPool<FogCooldownTable>();

            _getTableTask = GetFilthCooldown().AsTask();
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

        private void InitTable(List<FilthCooldownDTO> stats)
        {
            int entity = _world.NewEntity();
            ref FogCooldownTable fogCooldownTable = ref _fogCooldownTablePool.Add(entity);
            fogCooldownTable.Value = stats;
        }

        private async UniTask<List<FilthCooldownDTO>> GetFilthCooldown()
        {
            return await _balanceRequests.GetFilthCooldown();
        }
    }
}
