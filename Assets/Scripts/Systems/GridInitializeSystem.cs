using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;
using Unity.VisualScripting;
using UnityEngine;
using HexagonBarElement = Tonarchy.MiniGame.Components.HexagonBarElement;

namespace Tonarchy.MiniGame.Systems
{
    public class GridInitializeSystem : IEcsInitSystem
    {
        private readonly MapConfig _mapConfig;
        private readonly MapView _mapView;
        private readonly HexagonScrollbar _hexagonScrollbar;
        
        private EcsPool<GridPoint> _gridPointPool;
        private EcsPool<HexagonBarElement> _hexagonBarElementPool;
        
        private EcsPool<CameraComponent> _cameraComponentPool;

        private EcsFilter _cameraFilter;

        public GridInitializeSystem(MapConfig mapConfig, MapView mapView, HexagonScrollbar hexagonScrollbar)
        {
            _mapConfig = mapConfig;
            _mapView = mapView;
            _hexagonScrollbar = hexagonScrollbar;
        }
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _gridPointPool = world.GetPool<GridPoint>();
            _hexagonBarElementPool = world.GetPool<HexagonBarElement>();
            _cameraComponentPool = world.GetPool<CameraComponent>();

            _cameraFilter = world.Filter<CameraComponent>().End();

            _hexagonScrollbar.ElementClicked += OnPaletteClick;
        }

        private void OnPaletteClick(Sprite sprite)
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
                
                for (int i = bottomLeftLogical.x - 2; i < topRightLogical.x + 2; i += 2)
                {
                    for (int j = bottomLeftLogical.y - 2; j < topRightLogical.y + 2; j += 2)
                    {
                        int add = Mathf.Abs((j / 2) % 2);

                        Debug.Log(j + " " + add);
                        
                        HexagonView hexagonView = _mapView.InstantiateHexagon(LogicalToReal(new Vector2Int(i + add, j)));
                        hexagonView.SetBackground(sprite);
                        hexagonView.SetTransparency(0.2f);
                    }
                }
            }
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
        
        public Vector2 FindClosestRealCoord(Vector2 realCoord)
        {
            Vector2Int logicalCoord = RealToLogical(realCoord);
            return LogicalToReal(logicalCoord);
        }

    }
}