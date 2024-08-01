using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class RewardMaxAchievedAoRecord : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<MaxAchievedAO> _maxAchievedAoPool;
        private EcsPool<HexagonPrefabsList> _prefabsListPool;
        private EcsFilter _hexagonPrefabsListFilter;
        private EcsFilter _maxAchievedAoFilter;
        
        private EcsWorld _world;
        
        private DrawHexagonsButton _drawHexagonsButton;
        
        private int _lastRecord;

        public RewardMaxAchievedAoRecord(DrawHexagonsButton drawHexagonsButton)
        {
            _drawHexagonsButton = drawHexagonsButton;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            
            _maxAchievedAoPool = _world.GetPool<MaxAchievedAO>();
            _prefabsListPool = _world.GetPool<HexagonPrefabsList>();
            
            _hexagonPrefabsListFilter = _world.Filter<HexagonPrefabsList>().End();
            _maxAchievedAoFilter = _world.Filter<MaxAchievedAO>().End();
            
            //TODO : load from save data

            _lastRecord = _drawHexagonsButton.RecordToEarn;;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int maxAchievedAoEntity in _maxAchievedAoFilter)
            {
                ref MaxAchievedAO maxAchievedAo = ref _maxAchievedAoPool.Get(maxAchievedAoEntity);

                while (maxAchievedAo.Value >= _lastRecord)
                {
                    Reward();

                    _lastRecord += _drawHexagonsButton.RecordToEarn;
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
                    DeckManipulations.AddToDeck(_world, hexagonPrefab, 1);
                }
            }
        }
    }
}