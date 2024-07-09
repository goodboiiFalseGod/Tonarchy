using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class InitializeAOComponentsSystem : IEcsInitSystem
    {
        private EcsPool<AOBalance> _balancePool;
        private EcsPool<AOIncomeProgress> _progressPool;
        private EcsFilter _hexFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _balancePool = world.GetPool<AOBalance>();
            _progressPool = world.GetPool<AOIncomeProgress>();

            _hexFilter = world.Filter<Hexagon>().End();

            foreach (int hexEntity in _hexFilter)
            {
                ref AOBalance balance = ref _balancePool.Add(hexEntity);
                ref AOIncomeProgress progress = ref _progressPool.Add(hexEntity);

                balance.Currency = 0;
                progress.Progress = 0;
                progress.Cooldown = 0;
            }
        }
    }
}