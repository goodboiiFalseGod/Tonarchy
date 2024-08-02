using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class AddDrawsFromTimeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IncomesSettings _incomesSettings;
        private readonly DrawHexagonsButton _drawHexagonsButton;
        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsFilter _availableDrawsFilter;

        private DateTime _lastIncomeTime;

        public AddDrawsFromTimeSystem(IncomesSettings incomesSettings, DrawHexagonsButton drawHexagonsButton)
        {
            _incomesSettings = incomesSettings;
            _drawHexagonsButton = drawHexagonsButton;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _availableDrawsPool = world.GetPool<AvailableDraws>();
            _availableDrawsFilter = world.Filter<AvailableDraws>().End();

            int newEntity = world.NewEntity();
            ref AvailableDraws availableDraws = ref _availableDrawsPool.Add(newEntity);

            //TODO: get from save
            _lastIncomeTime = DateTime.Now.AddSeconds(_incomesSettings.NewDrawTickTime);
            
            availableDraws.Value = CalculateIncome(ref _lastIncomeTime, _incomesSettings.NewDrawCount, _incomesSettings.NewDrawTickTime);
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                availableDraws.Value += CalculateIncome(ref _lastIncomeTime, 1, _incomesSettings.NewDrawTickTime);
                _drawHexagonsButton.SetAvailableDraw(availableDraws.Value);
            }
        }
        
        private int CalculateIncome(ref DateTime fromTime, int income, float timeToEarn)
        {
            int result = 0;
            
            while (fromTime < DateTime.Now)
            {
                result += income;
                fromTime = fromTime.AddSeconds(timeToEarn);
            }

            return result;
        }
    }
}