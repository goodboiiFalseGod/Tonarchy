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
        private readonly RecordProgressBarView _recordProgressBarView;
        
        private EcsWorld _world;
        
        
        private int _lastRecord;

        public RewardMaxAchievedAoRecord(IncomesSettings incomesSettings, DrawHexagonsButton drawHexagonsButton, RecordProgressBarView recordProgressBarView)
        {
            _incomesSettings = incomesSettings;
            _drawHexagonsButton = drawHexagonsButton;
            _recordProgressBarView = recordProgressBarView;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            
            _maxAchievedAoPool = _world.GetPool<MaxAchievedAO>();
            _availableDrawsPool = _world.GetPool<AvailableDraws>();
            
            _availableDrawsFilter = _world.Filter<AvailableDraws>().End();
            _maxAchievedAoFilter = _world.Filter<MaxAchievedAO>().End();
            
            //TODO : load from save data

            _lastRecord = _incomesSettings.AoToNewRecord;;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int maxAchievedAoEntity in _maxAchievedAoFilter)
            {
                ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Get(maxAchievedAoEntity);
                
                _recordProgressBarView.SetProgress(maxAchievedAo.Value%_incomesSettings.AoToNewRecord, _incomesSettings.AoToNewRecord);

                while (maxAchievedAo.Value >= _lastRecord)
                {
                    Reward();

                    _lastRecord += _incomesSettings.AoToNewRecord;
                }
            }
        }

        private void Reward()
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);

                availableDraws.Value += _incomesSettings.RecordDrawReward;
                _drawHexagonsButton.SetAvailableDraw(availableDraws.Value);
            } 
        }
    }
}