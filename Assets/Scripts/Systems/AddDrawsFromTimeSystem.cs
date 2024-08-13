using System;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class AddDrawsFromTimeSystem : IEcsInitSystem, IEcsDestroySystem
    {
        private readonly IncomesSettings _incomesSettings;
        private readonly DrawHexagonsButton _drawHexagonsButton;
        private readonly RewardTimerView _rewardTimerView;
        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsPool<SavableEntity> _savableEntityPool;
        private EcsFilter _availableDrawsFilter;

        private DateTime _lastIncomeTime;

        public AddDrawsFromTimeSystem(
            IncomesSettings incomesSettings,
            DrawHexagonsButton drawHexagonsButton,
            RewardTimerView rewardTimerView
            )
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
            
            _rewardTimerView.Timer.seconds = _incomesSettings.NewDrawTickTime;
            _rewardTimerView.Timer.onTimerEnd.AddListener(AddIncome);
            _rewardTimerView.Timer.StartTimer();
        }

        private void AddIncome()
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                availableDraws.AvaialbleDraw += 1;
                _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
                _rewardTimerView.RewardTransitionScript.Move();
                _rewardTimerView.Timer.StartTimer();
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            _rewardTimerView.Timer.onTimerEnd.RemoveListener(AddIncome);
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