using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class StatsInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HeroStatsTable> _heroStatsPool;
        private EcsWorld _world;
        private Task<List<HeroStatsDTO>> _getStatsTask;

        private bool _stop;
        
        private readonly BalanceRequests _balanceRequests;

        public StatsInitializeSystem(BalanceRequests balanceRequests)
        {
            _balanceRequests = balanceRequests;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _heroStatsPool = _world.GetPool<HeroStatsTable>();

            _getStatsTask = GetHeroStats().AsTask();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_getStatsTask.IsCompleted || _stop)
            {
                return;
            }

            InitHeroes(_getStatsTask.Result);
            _stop = true;
        }

        private void InitHeroes(List<HeroStatsDTO> stats)
        {
            int entity = _world.NewEntity();
            ref HeroStatsTable heroStats = ref _heroStatsPool.Add(entity);
            heroStats.HeroStats = stats;
        }

        private async UniTask<List<HeroStatsDTO>> GetHeroStats()
        {
            return await _balanceRequests.GetHeroStats();
        }
    }
}
