using System;
using System.Linq;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Tonarchy.MiniGame.Systems
{
    public class SpawnNewHexagon : IEcsInitSystem, IEcsRunSystem
    {
        private readonly MapConfig _mapConfig;
        private readonly MapView _mapView;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<SavableEntity> _savableEntityPool;
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsPool<New> _newPool;
        private EcsPool<HexagonIncome> _aoIncomePool;
        private EcsPool<Tags> _tagsPool;
        private EcsPool<FyreCurrency> _fyreCurrencyPool;
        private EcsPool<GridUpdated> _gridUpdatedPool;
        
        private EcsFilter _selectedClickedFilter;

        private EcsWorld _world;
        
        private readonly IncomesSettings _incomesSettings;

        public SpawnNewHexagon(MapConfig mapConfig, MapView mapView, IncomesSettings incomesSettings)
        {
            _mapConfig = mapConfig;
            _mapView = mapView;
            _incomesSettings = incomesSettings;
        }
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _hexagonPool = _world.GetPool<Hexagon>();
            _hexagonPreviewPool = _world.GetPool<HexagonPreview>();
            _newPool = _world.GetPool<New>();
            _tagsPool = _world.GetPool<Tags>();
            _aoIncomePool = _world.GetPool<HexagonIncome>();
            _savableEntityPool = _world.GetPool<SavableEntity>();
            _fyreCurrencyPool = _world.GetPool<FyreCurrency>();
            _gridUpdatedPool = _world.GetPool<GridUpdated>();
            
            _selectedClickedFilter = _world.Filter<HexagonPreview>().Inc<Selected>().Inc<Clicked>().End();

            Load();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int selClickedEntity in _selectedClickedFilter)
            {
                int newHexagonEntity = _world.NewEntity();
                ref Hexagon hexagon = ref _hexagonPool.Add(newHexagonEntity);
                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(selClickedEntity);
                _newPool.Add(newHexagonEntity);
                _savableEntityPool.Add(newHexagonEntity);

                hexagonPreview.Prefab.EntityAuthoring.InitializeEntity(newHexagonEntity, _world);
                hexagon.View = hexagonPreview.View;
                hexagon.Position = hexagonPreview.Position;
                
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Add(newHexagonEntity);
                ref Tags tags = ref _tagsPool.Get(newHexagonEntity);

                if (tags.TagList.Contains("Buildings"))
                {
                    ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Add(newHexagonEntity);
                    fyreCurrency.Currency = 0;
                    fyreCurrency.NextIncomeTime = DateTime.Now.AddSeconds(_incomesSettings.FyreIncomeTime);
                    hexagonIncome.FyreIncome = true;
                }
                hexagonIncome.IncomeValue = hexagonPreview.Prefab.AdjacencyCalculator.CalculateAdditionalIncome(systems.GetWorld(), hexagon.Position);
                hexagon.View.AOIncomeView.SetValue(hexagonIncome.IncomeValue);
                
                hexagon.HexagonPrefab = hexagonPreview.Prefab;

                hexagon.Id = Guid.NewGuid().ToString();
                hexagon.View.HoldAvailable = true;
                
                hexagon.View.ClearOnClick();
                hexagon.View.SetTransparency(1f);
                hexagon.View.SetSelection(false);

                _hexagonPreviewPool.Del(selClickedEntity);

                RandomizeDecorations(ref hexagon);

                int gridUpdatedEvent = _world.NewEntity();
                _gridUpdatedPool.Add(gridUpdatedEvent);
            }
        }

        private void RandomizeDecorations(ref Hexagon hexagon)
        {
            int totalElements = hexagon.HexagonPrefab.BackgroundSprites.Count;
            int randomIndex = Random.Range(0, totalElements);
            if (randomIndex < hexagon.HexagonPrefab.BackgroundSprites.Count)
            {
                if (hexagon.HexagonPrefab.BackgroundSprites[randomIndex] != null)
                {
                    hexagon.View.SetBackgroundDecoration(hexagon.HexagonPrefab.BackgroundSprites[randomIndex]);
                }
            }
            
            totalElements = hexagon.HexagonPrefab.ForegroundSprites.Count + 1;
            int randomIndex1 = Random.Range(0, totalElements);
            if (randomIndex1 < hexagon.HexagonPrefab.ForegroundSprites.Count)
            {
                hexagon.View.SetForegroundDecoration1(hexagon.HexagonPrefab.ForegroundSprites[randomIndex1]);
            }
            
            totalElements = hexagon.HexagonPrefab.ForegroundSprites.Count + 1;
            randomIndex = Random.Range(0, totalElements);
            if (randomIndex < hexagon.HexagonPrefab.ForegroundSprites.Count && randomIndex != randomIndex1)
            {
                hexagon.View.SetForegroundDecoration2(hexagon.HexagonPrefab.ForegroundSprites[randomIndex]);
            }
        }

        private void Load()
        {
            EcsPool<HexagonPrefabsList> prefabsListPool = _world.GetPool<HexagonPrefabsList>();
            EcsFilter hexagonPrefabsFilter = _world.Filter<HexagonPrefabsList>().End();
            EcsPool<SerializableHexagon> serializableHexagonPool = _world.GetPool<SerializableHexagon>();
            EcsFilter serializableHexagonFilter = _world.Filter<SerializableHexagon>().Inc<HexagonIncome>().End();

            foreach (int serializableHexagonEntity in serializableHexagonFilter)
            {
                ref SerializableHexagon serializableHexagon =
                    ref serializableHexagonPool.Get(serializableHexagonEntity);
                
                ref Hexagon hexagon = ref _hexagonPool.Add(serializableHexagonEntity);
                _newPool.Add(serializableHexagonEntity);
                _savableEntityPool.Add(serializableHexagonEntity);

                HexagonPrefab hexagonPrefab = null;
                
                foreach (int prefabsListEntity in hexagonPrefabsFilter)
                {
                    ref HexagonPrefabsList hexagonPrefabsList = ref prefabsListPool.Get(prefabsListEntity);
                    string hexagonName = serializableHexagon.HexagonPrefabName;
                    hexagonPrefab = hexagonPrefabsList.Prefabs.FirstOrDefault(prefab => prefab.name == hexagonName);
                }

                hexagonPrefab.EntityAuthoring.InitializeEntity(serializableHexagonEntity, _world);
                hexagon.View = _mapView.InstantiateHexagon(LogicalToReal(serializableHexagon.Position));
                hexagon.View.SetBackground(hexagonPrefab.Sprite);
                hexagon.HexagonPrefab = hexagonPrefab;
                hexagon.Position = serializableHexagon.Position;
                hexagon.AppearanceModifier = serializableHexagon.AppearanceModifier;
                hexagon.Id = serializableHexagon.Id;
                hexagon.View.HoldAvailable = true;
                hexagon.View.SetSelection(false);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(serializableHexagonEntity);
                hexagon.View.AOIncomeView.SetValue(hexagonIncome.IncomeValue);
                hexagon.View.transform.position += Vector3.forward * hexagonPrefab.Layer;
                
                RandomizeDecorations(ref hexagon);
            }
        }
        
        public Vector2 LogicalToReal(Vector2Int logicalCoord)
        {
            return new Vector2(logicalCoord.x * _mapConfig.OffsetX, logicalCoord.y * _mapConfig.OffsetY);
        }
    }
}