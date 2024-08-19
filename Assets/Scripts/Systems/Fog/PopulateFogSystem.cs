using System;
using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;
using Unity.VisualScripting;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulateFogSystem : IEcsInitSystem, IEcsRunSystem
    {
        private const int Radius = 1;
        private readonly MapConfig _mapConfig;
        private EcsPoolInject<Hexagon> _hexagonPool;
        private EcsFilterInject<Inc<New>> _newHexagonFilter;
        private EcsFilterInject<Inc<Hexagon>> _hexagonFilter;
        private FogBorderView _fogBorderView;

        public PopulateFogSystem(MapConfig mapConfig, FogBorderView fogBorderView)
        {
            _mapConfig = mapConfig;
            _fogBorderView = fogBorderView;
        }

        public void Init(IEcsSystems systems)
        {
            PopulateFog();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var hexagonItem in _newHexagonFilter.Value)
            {
                PopulateFog();
            }
        }

        private void PopulateFog()
        {
            var positions = GetBorderPositions().Select(LogicalToReal);

            _fogBorderView.ClearFog();
            _fogBorderView.CreateFog(positions.ToList());
        }

        private List<Vector2Int> GetBorderPositions()
        {
            var takenPositions = new List<Vector2Int>();

            foreach (var hexagonEntity in _hexagonFilter.Value)
            {
                ref var hexagon = ref _hexagonPool.Value.Get(hexagonEntity);
                takenPositions.Add(hexagon.Position);
                Debug.Log(hexagon.Position);
            }
            
            takenPositions.Add(GridInitializeSystem.StatuePosition);

            var calculatedPositions = CollectPositions(takenPositions);
            var emptyPositions = GetEmptyPositions(calculatedPositions, takenPositions);

            return emptyPositions;

            // return new List<Vector2Int>();
        }

        private List<Vector2Int> GetEmptyPositions(List<Vector2Int> calculatedPositions, List<Vector2Int> takenPositions)
        {
            Debug.Log("calculatedPositions = " + calculatedPositions.Count);
            Debug.Log("takenPositions = " + takenPositions.Count);
            return calculatedPositions.Except(takenPositions).ToList();
        }

        private List<Vector2Int> CollectPositions(List<Vector2Int> takenPositions)
        {
            var positionsSet = new HashSet<Vector2Int>();
            
            foreach (var pos in takenPositions)
            {
                FindCloseObjects(pos, positionsSet);
            }

            return positionsSet.ToList();
        }
        
        private void FindCloseObjects(Vector2Int pos, HashSet<Vector2Int> calculatedPositions)
        {
            var halfSize = _mapConfig.LogicalXSize / 2;
            
            calculatedPositions.AddRange(new []{
                new Vector2Int(pos.x - _mapConfig.LogicalXSize, pos.y),
                new Vector2Int(pos.x - halfSize, pos.y + _mapConfig.LogicalXSize),
                new Vector2Int(pos.x + halfSize, pos.y + _mapConfig.LogicalXSize),
                new Vector2Int(pos.x + _mapConfig.LogicalXSize, pos.y),
                new Vector2Int(pos.x + halfSize, pos.y - _mapConfig.LogicalXSize),
                new Vector2Int(pos.x - halfSize, pos.y - _mapConfig.LogicalXSize)
            });
        }
        
        public Vector2 LogicalToReal(Vector2Int logicalCoord)
        {
            var yOffset = _mapConfig.OffsetY * 2;
            return new Vector2(
                logicalCoord.x * _mapConfig.OffsetX * 1.08f,
                logicalCoord.y * _mapConfig.OffsetY * 1.25f + yOffset);
        }
    }
}