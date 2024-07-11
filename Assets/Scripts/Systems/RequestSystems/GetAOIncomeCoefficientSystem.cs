using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class GetAOIncomeCoefficientSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<AOIncomeCoeffecientTable> _incomeCoefficientTablePool;
        private EcsWorld _world;
        private Task<List<AoIncomeCoefficientDTO>> _getTableTask;

        private bool _stop;
        
        private readonly BalanceRequests _balanceRequests;

        public GetAOIncomeCoefficientSystem(BalanceRequests balanceRequests)
        {
            _balanceRequests = balanceRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _incomeCoefficientTablePool = _world.GetPool<AOIncomeCoeffecientTable>();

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

        private void InitTable(List<AoIncomeCoefficientDTO> stats)
        {
            int entity = _world.NewEntity();
            ref AOIncomeCoeffecientTable subjectsIncomeTable = ref _incomeCoefficientTablePool.Add(entity);
            subjectsIncomeTable.Value = stats;
        }

        private async UniTask<List<AoIncomeCoefficientDTO>> GetSubjectsIncomeTable()
        {
            return await _balanceRequests.GetAoIncomeCoefficient();
        }
    }
}
