using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class AOToLvlUpInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HexLevelTable> _hexLevelTablePool;
        private EcsWorld _world;
        private Task<List<AoToLvlUpDTO>> _getTableTask;

        private bool _stop;
        
        private readonly BalanceRequests _balanceRequests;

        public AOToLvlUpInitializeSystem(BalanceRequests balanceRequests)
        {
            _balanceRequests = balanceRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _hexLevelTablePool = _world.GetPool<HexLevelTable>();

            _getTableTask = GetLevelUpTable().AsTask();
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

        private void InitTable(List<AoToLvlUpDTO> stats)
        {
            int entity = _world.NewEntity();
            ref HexLevelTable heroStats = ref _hexLevelTablePool.Add(entity);
            heroStats.Value = stats;
        }

        private async UniTask<List<AoToLvlUpDTO>> GetLevelUpTable()
        {
            return await _balanceRequests.GetAoToLvlUp();
        }
    }
}
