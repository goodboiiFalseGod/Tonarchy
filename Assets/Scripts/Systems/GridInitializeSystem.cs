using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class GridInitializeSystem : IEcsInitSystem, IEcsRunSystem
    {
        public static Vector2Int StatuePosition = new(0, 0);
        private readonly MapConfig _mapConfig;
        private readonly MapView _mapView;
        private readonly HexagonScrollbar _hexagonScrollbar;
        private readonly ClaimNewPackView _claimNewPackView;

        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsPool<New> _newPool;
        private EcsPool<CameraComponent> _cameraComponentPool;

        private EcsFilter _previewFilter;
        private EcsFilter _cameraFilter;
        private EcsFilter _selectedClickedFilter;
        private List<HexagonView> _hexagonViewList;

        private EcsWorld _world;

        private HexagonPrefab _currentPrefab;
        private HexagonBarElement _currentBarElement;
        
        public GridInitializeSystem(
            MapConfig mapConfig,
            MapView mapView,
            HexagonScrollbar hexagonScrollbar,
            ClaimNewPackView claimNewPackView
            )
        {
            _mapConfig = mapConfig;
            _mapView = mapView;
            _hexagonScrollbar = hexagonScrollbar;
            _claimNewPackView = claimNewPackView;
        }
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _hexagonViewList = new List<HexagonView>();

            _hexagonPreviewPool = _world.GetPool<HexagonPreview>();
            _newPool = _world.GetPool<New>();
            _cameraComponentPool = _world.GetPool<CameraComponent>();
            _hexagonPool = _world.GetPool<Hexagon>();

            _previewFilter = _world.Filter<HexagonPreview>().End();
            _cameraFilter = _world.Filter<CameraComponent>().End();
            _selectedClickedFilter = _world.Filter<Hexagon>().Inc<New>().End();

            _hexagonScrollbar.Initialize(_world);
            _hexagonScrollbar.ElementClicked += OnPaletteClick;

            CreateStatue();
        }

        private void CreateStatue()
        {
            _mapView.InstantiateStatue(LogicalToReal(new Vector2Int(0, 0)));
        }

        private void OnPaletteClick(HexagonPrefab hexagonPrefab, HexagonBarElement barElement)
        {
            Clear();

            if (_currentPrefab == hexagonPrefab)
            {
                Clear();
                _hexagonScrollbar.ClearSelection();
                _currentPrefab = null;
                _currentBarElement = null;
                return;
            }
            
            _currentPrefab = hexagonPrefab;
            _currentBarElement = barElement;
            
            foreach (int cameraEntity in _cameraFilter)
            {
                ref CameraComponent cameraComponent = ref _cameraComponentPool.Get(cameraEntity);
                float width = cameraComponent.CameraView.pixelWidth;
                float height = cameraComponent.CameraView.pixelHeight;
                Vector2 bottomLeft = cameraComponent.CameraView.ScreenToWorldPoint(new Vector2 (0, 0));
                Vector2 topRight = cameraComponent.CameraView.ScreenToWorldPoint(new Vector2 (width, height));
                
                Vector2Int bottomLeftLogical = RealToLogical(bottomLeft);
                Vector2Int topRightLogical = RealToLogical(topRight);

                int xOffset = 2;
                int yOffset = 2;
                
                for (int i = bottomLeftLogical.x - xOffset * _mapConfig.LogicalXSize; i < topRightLogical.x + xOffset * _mapConfig.LogicalXSize; i += _mapConfig.LogicalXSize)
                {
                    for (int j = bottomLeftLogical.y - yOffset * _mapConfig.LogicalYSize; j < topRightLogical.y + yOffset * _mapConfig.LogicalYSize; j += _mapConfig.LogicalYSize)
                    {
                        int add = Mathf.Abs((j / _mapConfig.LogicalYSize) % 2);

                        Vector2Int position = new Vector2Int(i + add, j);

                        if (position == StatuePosition)
                        {
                            continue;
                        }

                        if (!hexagonPrefab.PlacementChecker.CanPlace(_world, position))
                        {
                            continue;
                        }
                        
                        HexagonView hexagonView = _mapView.InstantiateHexagon(LogicalToReal(position));
                        hexagonView.SetBackground(hexagonPrefab.Sprite);
                        hexagonView.SetTransparency(0f);
                        hexagonView.SetSelection(true);
                        hexagonView.transform.position += Vector3.forward * hexagonPrefab.Layer;
                        
                        _hexagonViewList.Add(hexagonView);

                        int newEntity = _world.NewEntity();
                        ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Add(newEntity);
                        hexagonPreview.Prefab = hexagonPrefab;
                        hexagonPreview.View = hexagonView;
                        hexagonPreview.Position = position;
                        _newPool.Add(newEntity);
                    }
                }
            }
        }

        private void Clear()
        {
            foreach (int previewEntity in _previewFilter)
            {
                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(previewEntity);
                _mapView.DestroyHexagon(hexagonPreview.View);
                _world.DelEntity(previewEntity);
            }
            
            _hexagonViewList.Clear();
        }
        
        public Vector2 LogicalToReal(Vector2Int logicalCoord)
        {
            return new Vector2(logicalCoord.x * _mapConfig.OffsetX, logicalCoord.y * _mapConfig.OffsetY);
        }
        
        public Vector2Int RealToLogical(Vector2 realCoord)
        {
            int x = Mathf.RoundToInt(realCoord.x / _mapConfig.OffsetX);
            int y = Mathf.RoundToInt(realCoord.y / _mapConfig.OffsetY);

            if (x % 2 != 0)
            {
                x--;
            }

            if (y % 2 != 0)
            {
                y--;
            }
            
            return new Vector2Int(x, y);
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int selClickedEntity in _selectedClickedFilter)
            {
                if (_currentPrefab == null)
                {
                    return;
                }
                
                _hexagonScrollbar.ClearSelection();
                ref DeckItem deckItem = ref DeckManipulations<DeckItem>.RemoveFromDeck(_world, _currentPrefab, 1);
                _currentPrefab = null;
                _currentBarElement = null;
                Clear();
            }
        }
    }
}