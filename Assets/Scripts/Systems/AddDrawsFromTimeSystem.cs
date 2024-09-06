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
        
        private EcsPool<DateTimeNow> _dateTimeNowPool;
        private EcsFilter _dateTimeFilter;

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

            _dateTimeFilter = world.Filter<DateTimeNow>().End();
            _dateTimeNowPool = world.GetPool<DateTimeNow>();
            
            if (_availableDrawsFilter.GetEntitiesCount() <= 0)
            {
                int newEntity = world.NewEntity();
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Add(newEntity);
                _savableEntityPool.Add(newEntity);
                
                foreach (int dateTimeEntity in _dateTimeFilter)
                {
                    DateTimeNow dateTimeNow = _dateTimeNowPool.Get(dateTimeEntity);
                    availableDraws.NextIncomeTime = dateTimeNow.DateTime.AddSeconds(_incomesSettings.NewDrawTickTime);
                }

                availableDraws.AvaialbleDraw = 0;
                _drawHexagonsButton.SetAvailableDraw(0);
            }
            else
            {
                foreach (int availableDrawsEntity in _availableDrawsFilter)
                {
                    _savableEntityPool.Add(availableDrawsEntity);
                    ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);
                    
                    foreach (int dateTimeEntity in _dateTimeFilter)
                    {
                        ref DateTimeNow dateTimeNow = ref _dateTimeNowPool.Get(dateTimeEntity);
                        availableDraws.AvaialbleDraw += CalculateIncome(ref availableDraws.NextIncomeTime, dateTimeNow.DateTime, _incomesSettings.NewDrawCount, _incomesSettings.NewDrawTickTime);
                    }
                    
                    _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
                }
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                foreach (int dateTimeEntity in _dateTimeFilter)
                {
                    ref DateTimeNow dateTimeNow = ref _dateTimeNowPool.Get(dateTimeEntity);
                    
                    ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                    int income = CalculateIncome(ref availableDraws.NextIncomeTime, dateTimeNow.DateTime, _incomesSettings.NewDrawCount, _incomesSettings.NewDrawTickTime);
                
                    _rewardTimerView.SetTime(availableDraws.NextIncomeTime - dateTimeNow.DateTime);
                
                    if (income > 0 && availableDraws.AvaialbleDraw != income)
                    {
                        availableDraws.AvaialbleDraw = income;
                        _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
                        _rewardTimerView.RewardTransitionScript.Move();
                    }
                }
            }
        }
        
        private int CalculateIncome(ref DateTime nextIncome, DateTime now, int income, float timeToEarn)
        {
            int result = 0;

            if (now > nextIncome)
            {
                result += income;
            }
            
            return result;
        }
    }
}