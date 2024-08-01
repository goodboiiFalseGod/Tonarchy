using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class RewardMaxAchievedAoRecord : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IncomesSettings _incomesSettings;
        private EcsPool<MaxAchievedAO> _maxAchievedAoPool;
        private EcsPool<HexagonPrefabsList> _prefabsListPool;
        private EcsFilter _hexagonPrefabsListFilter;
        private EcsFilter _maxAchievedAoFilter;
        
        private EcsWorld _world;
        
        
        private int _lastRecord;

        public RewardMaxAchievedAoRecord(IncomesSettings incomesSettings)
        {
            _incomesSettings = incomesSettings;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            
            _maxAchievedAoPool = _world.GetPool<MaxAchievedAO>();
            _prefabsListPool = _world.GetPool<HexagonPrefabsList>();
            
            _hexagonPrefabsListFilter = _world.Filter<HexagonPrefabsList>().End();
            _maxAchievedAoFilter = _world.Filter<MaxAchievedAO>().End();
            
            //TODO : load from save data

            _lastRecord = _incomesSettings.AoToNewRecord;;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int maxAchievedAoEntity in _maxAchievedAoFilter)
            {
                ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Get(maxAchievedAoEntity);

                while (maxAchievedAo.Value >= _lastRecord)
                {
                    Reward();

                    _lastRecord += _incomesSettings.AoToNewRecord;
                }
            }
        }

        private void Reward()
        {
            foreach (int prefabsListEntity in _hexagonPrefabsListFilter)
            {
                ref HexagonPrefabsList hexagonPrefabsList = ref _prefabsListPool.Get(prefabsListEntity);
               
                foreach (HexagonPrefab hexagonPrefab in hexagonPrefabsList.Prefabs)
                {
                    DeckManipulations.AddToDeck(_world, hexagonPrefab, _incomesSettings.RecordDrawReward);
                }   
            }
        }
    }
}