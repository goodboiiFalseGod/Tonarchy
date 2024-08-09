using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class RewardMaxAchievedAoRecord : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IncomesSettings _incomesSettings;
        private EcsPool<MaxAchievedAO> _maxAchievedAoPool;
        private EcsFilter _maxAchievedAoFilter;
        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsFilter _availableDrawsFilter;
        private readonly DrawHexagonsButton _drawHexagonsButton;
        private readonly RewardCounterView _rewardCounterView;
        
        private EcsWorld _world;

        public RewardMaxAchievedAoRecord(
            IncomesSettings incomesSettings,
            DrawHexagonsButton drawHexagonsButton,
            RewardCounterView rewardCounterView
        )
        {
            _incomesSettings = incomesSettings;
            _drawHexagonsButton = drawHexagonsButton;
            _rewardCounterView = rewardCounterView;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            
            _maxAchievedAoPool = _world.GetPool<MaxAchievedAO>();
            _availableDrawsPool = _world.GetPool<AvailableDraws>();
            
            _availableDrawsFilter = _world.Filter<AvailableDraws>().End();
            _maxAchievedAoFilter = _world.Filter<MaxAchievedAO>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int maxAchievedAoEntity in _maxAchievedAoFilter)
            {
                ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Get(maxAchievedAoEntity);
                
                _rewardCounterView.RecordProgressBarView.SetProgress(maxAchievedAo.MaxAchievedAo % _incomesSettings.AoToNewRecord, _incomesSettings.AoToNewRecord);

                while (maxAchievedAo.MaxAchievedAo >= maxAchievedAo.LastRecord)
                {
                    Reward();

                    maxAchievedAo.LastRecord += _incomesSettings.AoToNewRecord;
                }
            }
        }

        private void Reward()
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                availableDraws.AvaialbleDraw += _incomesSettings.RecordDrawReward;
                _drawHexagonsButton.SetAvailableDraw(availableDraws.AvaialbleDraw);
            }
            _rewardCounterView.RewardTransitionScript.Move();
        }
    }
}