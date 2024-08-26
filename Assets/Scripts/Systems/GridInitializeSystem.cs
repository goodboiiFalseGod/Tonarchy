using System.Collections.Generic;
using Components;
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
        private const int OverFogLayer = 9;
        private readonly MapConfig _mapConfig;
        private readonly MapView _mapView;
        private readonly HexagonScrollbar _hexagonScrollbar;
        private readonly IncomeViewPool _incomeViewPool;
        private readonly AcceptDeclineButtonsView _acceptDeclineButtonsView;
        
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsPool<New> _newPool;
        private EcsPool<CameraComponent> _cameraComponentPool;
        private EcsPool<Hexagon> _hexagonPool;

        private EcsFilter _previewFilter;
        private EcsFilter _cameraFilter;
        private EcsFilter _selectedClickedFilter;
        private EcsFilter _gridUpdatedFilter;

        private EcsWorld _world;

        private HexagonPrefab _currentPrefab;
        private HexagonBarElement _currentBarElement;

        private Queue<HexagonView> _hexagonViewsPool;
        private List<HexagonView> _hexagonViews;
        
        public GridInitializeSystem(
            MapConfig mapConfig,
            MapView mapView,
            HexagonScrollbar hexagonScrollbar, IncomeViewPool incomeViewPool, AcceptDeclineButtonsView acceptDeclineButtonsView)
        {
            _mapConfig = mapConfig;
            _mapView = mapView;
            _hexagonScrollbar = hexagonScrollbar;
            _incomeViewPool = incomeViewPool;
            _acceptDeclineButtonsView = acceptDeclineButtonsView;
        }
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _hexagonViewsPool = new Queue<HexagonView>();
            _hexagonViews = new List<HexagonView>();

            _hexagonPreviewPool = _world.GetPool<HexagonPreview>();
            _newPool = _world.GetPool<New>();
            _cameraComponentPool = _world.GetPool<CameraComponent>();

            _previewFilter = _world.Filter<HexagonPreview>().End();
            _cameraFilter = _world.Filter<CameraComponent>().End();
            _selectedClickedFilter = _world.Filter<Hexagon>().Inc<New>().End();
            _gridUpdatedFilter = _world.Filter<GridUpdated>().End();
            _hexagonPool = _world.GetPool<Hexagon>();

            _hexagonScrollbar.Initialize(_world);
            _hexagonScrollbar.ElementClicked += OnPaletteClick;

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
                
                _incomeViewPool.HideAll();
                _incomeViewPool.HideIncomeSources();
                _acceptDeclineButtonsView.Toggle(false);
                return;
            }
            
            _currentPrefab = hexagonPrefab;
            _currentBarElement = barElement;
            
            GenerateGrid(hexagonPrefab);
        }

        private void GenerateGrid(HexagonPrefab hexagonPrefab)
        {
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
                        
                        if (hexagonPrefab.PlacementChecker.CanPlace(_world, position))
                        {
                            CreatePhantom(hexagonPrefab, position, 0f, OverFogLayer);
                        }
                        else if (hexagonPrefab.MergeChecker.CanPlace(_world, position) != null)
                        {
                            CreatePhantom(hexagonPrefab.MergeChecker.CanPlace(_world, position), position, 0.25f, OverFogLayer);
                        }
                        else
                        {
                            CreatePhantom(null, position, 0f, OverFogLayer);
                        }
                    }
                }
            }
        }

        private void CreatePhantom(HexagonPrefab hexagonPrefab, Vector2Int position, float transparency, int layer)
        {
            HexagonView hexagonView = GetOrCreateHexagonView();
            hexagonView.transform.position = LogicalToReal(position);
            
            hexagonView.SetTransparency(transparency);
            hexagonView.SetLayer(layer);
            if (hexagonPrefab == null)
            {
                hexagonView.SetSelection(SelectionView.SelectionType.Red);
                return;
            }
            
            hexagonView.Initialize(hexagonPrefab.Sprite, hexagonPrefab.name);
            hexagonView.SetSelection(SelectionView.SelectionType.Gold);
            hexagonView.transform.position += Vector3.forward * hexagonPrefab.Layer;

            int newEntity = _world.NewEntity();
            ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Add(newEntity);
            hexagonPreview.Prefab = hexagonPrefab;
            hexagonPreview.View = hexagonView;
            hexagonPreview.Position = position;
            _newPool.Add(newEntity);

            if (hexagonPrefab.HexagonLayer == HexagonPrefab.HexagonLayers.Building)
            {
                hexagonPreview.Fyre = true;
            }
            else
            {
                hexagonPreview.Fyre = false;
            }
        }

        private void Clear()
        {
            _incomeViewPool.HideAll();
            //_incomeViewPool.HideIncomeSources();
            
            foreach (int previewEntity in _previewFilter)
            {
                _world.DelEntity(previewEntity);
            }

            _hexagonViewsPool.Clear();
            
            foreach (HexagonView hexagonView in _hexagonViews)
            {
                hexagonView.gameObject.SetActive(false);
                hexagonView.ClearOnClick();
                _hexagonViewsPool.Enqueue(hexagonView);
            }
        }
        
        private HexagonView GetOrCreateHexagonView()
        {
            HexagonView hexagonView;
            
            if (_hexagonViewsPool.Count > 0)
            {
                hexagonView = _hexagonViewsPool.Dequeue();
                hexagonView.gameObject.SetActive(true);
            }
            else
            {
                hexagonView = _mapView.InstantiateHexagon(Vector2.zero);
                _hexagonViews.Add(hexagonView);
            }
            
            return hexagonView;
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
            if (_currentPrefab == null)
            {
                return;
            }
            
            foreach (int selClickedEntity in _selectedClickedFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(selClickedEntity);
                _hexagonViews.Remove(hexagon.View);
                
                _hexagonScrollbar.ClearSelection();
                ref DeckItem deckItem = ref DeckManipulations<DeckItem>.RemoveFromDeck(_world, _currentPrefab, 1);
                _currentPrefab = null;
                _currentBarElement = null;
                Clear();
            }
            
            if (_currentPrefab == null)
            {
                return;
            }

            if (_gridUpdatedFilter.GetEntitiesCount() > 0)
            {
                Clear();
                GenerateGrid(_currentPrefab);
            }
        }
    }
}