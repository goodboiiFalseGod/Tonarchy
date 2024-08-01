using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class DrawHexagonButtonClickInitialize : IEcsInitSystem
    {
        private DrawHexagonsButton _drawHexagonsButton;
        private EcsWorld _world;
        private EcsPool<HexagonPrefabsList> _prefabsListPool;
        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsFilter _prefabsListFilter;
        private EcsFilter _availableDrawsFilter;

        public DrawHexagonButtonClickInitialize(DrawHexagonsButton drawHexagonsButton)
        {
            _drawHexagonsButton = drawHexagonsButton;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _prefabsListPool = _world.GetPool<HexagonPrefabsList>();
            _availableDrawsPool = _world.GetPool<AvailableDraws>();
            _prefabsListFilter = _world.Filter<HexagonPrefabsList>().End();
            _availableDrawsFilter = _world.Filter<AvailableDraws>().End();

            _drawHexagonsButton.Clicked += OnDrawClick;
        }

        private void OnDrawClick()
        {
            foreach (int prefabsListEntity in _prefabsListFilter)
            {
                ref HexagonPrefabsList hexagonPrefabsList = ref _prefabsListPool.Get(prefabsListEntity);

                foreach (int availableDrawsEntity in _availableDrawsFilter)
                {
                    ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);    
                                    
                    foreach (HexagonPrefab hexagonPrefab in hexagonPrefabsList.Prefabs)
                    {
                        DeckManipulations.AddToDeck(_world, hexagonPrefab, availableDraws.Value);
                    }
                }
            }
            
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref AvailableDraws availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);    
                                    
                availableDraws.Value = 0;
                _drawHexagonsButton.SetAvailableDraw(availableDraws.Value);
            }
        }
    }
}