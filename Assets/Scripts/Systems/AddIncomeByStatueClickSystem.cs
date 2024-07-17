using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Systems
{
    public class AddIncomeByStatueClickSystem : IEcsInitSystem, IEcsRunSystem
    {
        private const int ClickIncomeBalance = 1;
        private EcsFilter _clickedFilter;
        private EcsFilter _walletFilter;
        private EcsPoolInject<Hexagon> _hexagonPool;
        private EcsPoolInject<AOBalance> _balancePool;

        private IUserService _userService;

        public AddIncomeByStatueClickSystem(IUserService userService)
        {
            _userService = userService;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _clickedFilter = world.Filter<Hexagon>().Inc<Clicked>().End();
            _walletFilter = world.Filter<Wallet>().Inc<AOBalance>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var hexEntity in _clickedFilter)
            {
                ref var hex = ref _hexagonPool.Value.Get(hexEntity);
                if (hex.Type != BiomeType.Statue)
                {
                    continue;
                }
                
                hex.View.StatueView.ShowIncomeEffect();

                foreach (var walletEntity in _walletFilter)
                {
                    ref AOBalance walletBalance = ref _balancePool.Value.Get(walletEntity);
                    walletBalance.Currency += ClickIncomeBalance;

                    _userService.AddIncome(ClickIncomeBalance);
                }
            }
        }
    }
}