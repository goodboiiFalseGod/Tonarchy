using System;
using System.Collections.Generic;
using Components;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Core.StateMachine;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class DrawHexagonButtonClickInitialize : IEcsInitSystem
    {
        private DrawHexagonsButton _drawHexagonsButton;
        private readonly IncomesSettings _incomesSettings;
        private EcsWorld _world;
        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsPoolInject<ClaimModalOpened> _claimModalOpenedPool;
        private EcsFilter _availableDrawsFilter;
        private StateRequester _stateRequester;

        private EcsFilterInject<Inc<ClaimItem>> _claimItemFilter;
        private EcsPoolInject<ClaimItem> _claimItemPool;
        
        private EcsPool<DateTimeNow> _dateTimeNowPool;
        private EcsFilter _dateTimeFilter;
        
        public DrawHexagonButtonClickInitialize(
            DrawHexagonsButton drawHexagonsButton,
            StateRequester stateRequester, IncomesSettings incomesSettings)
        {
            _drawHexagonsButton = drawHexagonsButton;
            _stateRequester = stateRequester;
            _incomesSettings = incomesSettings;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            
            _world.GetPool<HexagonPrefabsList>();
            _availableDrawsPool = _world.GetPool<AvailableDraws>();
            _world.Filter<HexagonPrefabsList>().End();
            _availableDrawsFilter = _world.Filter<AvailableDraws>().End();

            _drawHexagonsButton.Clicked += OnDrawClick;
            
            _dateTimeFilter = _world.Filter<DateTimeNow>().End();
            _dateTimeNowPool = _world.GetPool<DateTimeNow>();

            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);
                if (availableDraws.AvaialbleDraw > 0)
                {
                    OnDrawClick();
                }
            }
        }

        private void OnDrawClick()
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                if (availableDraws.AvaialbleDraw <= 0)
                {
                    return;
                }

                int draws = availableDraws.AvaialbleDraw * _incomesSettings.PackSizeOnOneDraw;
                while (draws > 0)
                {
                    CalculateDraw(availableDraws.AvaialbleDraw);
                    
                    draws -= 1;
                }

                availableDraws.AvaialbleDraw = 0;
                
                _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);

                foreach (int dateTimeEntity in _dateTimeFilter)
                {
                    DateTimeNow dateTimeNow = _dateTimeNowPool.Get(dateTimeEntity);
                    
                    if ((dateTimeNow.DateTime - availableDraws.NextIncomeTime).TotalSeconds > 0)
                    {
                        availableDraws.NextIncomeTime = dateTimeNow.DateTime.AddSeconds(_incomesSettings.NewDrawTickTime);
                    }
                }
            }

            var eventEntity = _world.NewEntity();
            _claimModalOpenedPool.Value.Add(eventEntity);
            
            _stateRequester.GoToState(StateTrigger.ClaimNewPack);
            
            HapticFeedback.TriggerHapticFeedback(HapticFeedback.NotificationType.Success);
        }

        private void CalculateDraw(int availableDraws)
        {
            float totalWeight = 0f;
            Dictionary<HexagonPrefab, float> weights = new Dictionary<HexagonPrefab, float>();
            foreach (int deckItemEntity in _claimItemFilter.Value)
            {
                ref var claimItem = ref _claimItemPool.Value.Get(deckItemEntity);
                float weight = claimItem.HexagonPrefab.AppearanceCalculator.Calculate(_world);
                totalWeight += weight;
                weights[claimItem.HexagonPrefab] = weight;
            }
            
            float randomNumber = UnityEngine.Random.Range(0f, totalWeight);

            bool full = false;
            
            foreach (var prefabWeight in weights)
            {
                if (randomNumber <= prefabWeight.Value)
                {
                    var item = DeckManipulations<ClaimItem>.FindDeckItem(_world, prefabWeight.Key);

                    if (item.Count >= 3 && !full)
                    {
                        continue;
                    }
                    
                    DeckManipulations<ClaimItem>.AddToDeck(_world, prefabWeight.Key, 1);
                    break;
                }
                
                foreach (int claimItemEntity in DeckManipulations<ClaimItem>.FindAll(_world))
                {
                    ref ClaimItem claimItem = ref _world.GetPool<ClaimItem>().Get(claimItemEntity);

                    if (claimItem.Count < 3)
                    {
                        full = false;
                        break;
                    }
                    else
                    {
                        full = true;
                    }
                }
                
                randomNumber -= prefabWeight.Value;
            }
        }
    }
}