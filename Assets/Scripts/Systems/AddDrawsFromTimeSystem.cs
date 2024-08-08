using System;
using Components;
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
        private EcsPool<SavableEntity> _savableEntityPool;
        private EcsFilter _availableDrawsFilter;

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
            _savableEntityPool = world.GetPool<SavableEntity>();

            if (_availableDrawsFilter.GetEntitiesCount() <= 0)
            {
                int newEntity = world.NewEntity();
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Add(newEntity);
                _savableEntityPool.Add(newEntity);
                availableDraws.NextIncomeTime = DateTime.Now.AddSeconds(_incomesSettings.NewDrawTickTime);
                availableDraws.AvaialbleDraw = CalculateIncome(ref availableDraws.NextIncomeTime, _incomesSettings.NewDrawCount, _incomesSettings.NewDrawTickTime);
            }
            else
            {
                foreach (int availableDrawsEntity in _availableDrawsFilter)
                {
                    _savableEntityPool.Add(availableDrawsEntity);
                    ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);
                    availableDraws.AvaialbleDraw += CalculateIncome(ref availableDraws.NextIncomeTime, _incomesSettings.NewDrawCount, _incomesSettings.NewDrawTickTime);
                }
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                availableDraws.AvaialbleDraw += CalculateIncome(ref availableDraws.NextIncomeTime, 1, _incomesSettings.NewDrawTickTime);
                _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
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