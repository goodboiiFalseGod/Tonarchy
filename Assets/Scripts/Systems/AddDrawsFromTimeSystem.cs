using System;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class AddDrawsFromTimeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IncomesSettings _incomesSettings;
        private readonly DrawHexagonsButton _drawHexagonsButton;
        private readonly RewardTimerView _rewardTimerView;
        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsPool<SavableEntity> _savableEntityPool;
        private EcsFilter _availableDrawsFilter;

        public AddDrawsFromTimeSystem(IncomesSettings incomesSettings, DrawHexagonsButton drawHexagonsButton, RewardTimerView rewardTimerView)
        {
            _incomesSettings = incomesSettings;
            _drawHexagonsButton = drawHexagonsButton;
            _rewardTimerView = rewardTimerView;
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
                    _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
                }
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                int income = CalculateIncome(ref availableDraws.NextIncomeTime, _incomesSettings.NewDrawCount, _incomesSettings.NewDrawTickTime);

                if (availableDraws.AvaialbleDraw == 0)
                {
                    _rewardTimerView.SetTime(availableDraws.NextIncomeTime - DateTime.Now);
                }
                else
                {
                    _rewardTimerView.SetTime(TimeSpan.Zero);
                }
                
                if (income > 0 && availableDraws.AvaialbleDraw != income)
                {
                    availableDraws.AvaialbleDraw = income;
                    _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
                    _rewardTimerView.RewardTransitionScript.Move();
                }
            }
        }
        
        private int CalculateIncome(ref DateTime nextIncome, int income, float timeToEarn)
        {
            int result = 0;
            
            while (DateTime.Now > nextIncome)
            {
                result += income;
                nextIncome = DateTime.Now.AddSeconds(timeToEarn);
            }

            return result;
        }
    }
}