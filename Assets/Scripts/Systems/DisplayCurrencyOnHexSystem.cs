using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class DisplayCurrencyOnHexSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<Hexagon> _hexPool;
        private EcsPool<AOBalance> _balancePool;

        private EcsFilter _hexFiler;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _balancePool = world.GetPool<AOBalance>();
            _hexPool = world.GetPool<Hexagon>();

            _hexFiler = world.Filter<Hexagon>().Inc<AOBalance>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int hexEntity in _hexFiler)
            {
                ref AOBalance balance = ref _balancePool.Get(hexEntity);
                ref Hexagon hex = ref _hexPool.Get(hexEntity);
                
                hex.View.CurrencyView.SetValue(balance.Currency);
            }
        }
    }
}