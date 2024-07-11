using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class GetSubjectsToAoInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<SubjectsIncomeTable> _hexLevelTablePool;
        private EcsWorld _world;
        private Task<List<SubjectsToAoDTO>> _getTableTask;

        private bool _stop;
        
        private readonly BalanceRequests _balanceRequests;

        public GetSubjectsToAoInitializeSystem(BalanceRequests balanceRequests)
        {
            _balanceRequests = balanceRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _hexLevelTablePool = _world.GetPool<SubjectsIncomeTable>();

            _getTableTask = GetSubjectsIncomeTable().AsTask();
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

        private void InitTable(List<SubjectsToAoDTO> stats)
        {
            int entity = _world.NewEntity();
            ref SubjectsIncomeTable subjectsIncomeTable = ref _hexLevelTablePool.Add(entity);
            subjectsIncomeTable.Value = stats;
        }

        private async UniTask<List<SubjectsToAoDTO>> GetSubjectsIncomeTable()
        {
            return await _balanceRequests.GetSubjectsToAo();
        }
    }
}
