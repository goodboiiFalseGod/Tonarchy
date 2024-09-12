using System;
using System.Collections.Generic;
using System.Linq;
using Components;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Tonarchy.MiniGame.Systems
{
    public class SpawnNewHexagon : IEcsInitSystem
    {
        public static Dictionary<Vector2Int, List<HexagonView>> _positionView;
        
        private const int GroundLayer = 0;
        private readonly MapConfig _mapConfig;
        private readonly MapView _mapView;
        private readonly AOAdjencyView _aoAdjencyView;
        private readonly IncomeViewPool _incomeViewPool;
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

        private readonly AcceptDeclineButtonsView _acceptDeclineButtonsView;

        public SpawnNewHexagon(MapConfig mapConfig, MapView mapView, IncomesSettings incomesSettings, AOAdjencyView aoAdjencyView, AcceptDeclineButtonsView acceptDeclineButtonsView, IncomeViewPool incomeViewPool)
        {
            _mapConfig = mapConfig;
            _mapView = mapView;
            _incomesSettings = incomesSettings;
            _aoAdjencyView = aoAdjencyView;
            _acceptDeclineButtonsView = acceptDeclineButtonsView;
            _incomeViewPool = incomeViewPool;
        }
        
        public void Init(IEcsSystems systems)
        {
            _positionView = new Dictionary<Vector2Int, List<HexagonView>>();
            _world = systems.GetWorld();
            _hexagonPool = _world.GetPool<Hexagon>();
            _hexagonPreviewPool = _world.GetPool<HexagonPreview>();
            _newPool = _world.GetPool<New>();
            _tagsPool = _world.GetPool<Tags>();
            _aoIncomePool = _world.GetPool<HexagonIncome>();
            _savableEntityPool = _world.GetPool<SavableEntity>();
            _fyreCurrencyPool = _world.GetPool<FyreCurrency>();
            _gridUpdatedPool = _world.GetPool<GridUpdated>();
            
            _selectedClickedFilter = _world.Filter<HexagonPreview>().Inc<Selected>().End();

            _acceptDeclineButtonsView.AcceptClicked += SpawnHexagon;

            CreateStatue();
            
            Load();
        }
        
        private void CreateStatue()
        {
            int newHexagonEntity = _world.NewEntity();
            ref Hexagon hexagon = ref _hexagonPool.Add(newHexagonEntity);
            hexagon.Position = new Vector2Int(0, 0);
            EcsPool<Tags> tags = _world.GetPool<Tags>();
            ref Tags tag = ref tags.Add(newHexagonEntity);
            tag.TagList = new List<string>();
            tag.TagList.Add("Statue");
            EcsPool<Service> servicePool = _world.GetPool<Service>();
            servicePool.Add(newHexagonEntity);
            _mapView.InstantiateStatue(LogicalToReal(new Vector2Int(0, 0), false));
        }

        private void SpawnHexagon()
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
                
                hexagonIncome.IncomeValue = Mathf.Clamp(hexagonPreview.Prefab.AdjacencyCalculator.CalculateAdditionalIncome(_world, hexagon.Position), 0, float.MaxValue) ;

                if (tags.TagList.Contains("Building"))
                {
                    ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Add(newHexagonEntity);
                    fyreCurrency.Currency = 0;
                    fyreCurrency.NextIncomeTime = DateTime.Now.AddSeconds(_incomesSettings.FyreIncomeTime);
                    hexagonIncome.FyreIncome = true;
                }
                else
                {
                    _aoAdjencyView.AnimateIncome(hexagon.View.transform);
                }
                
                hexagon.HexagonPrefab = hexagonPreview.Prefab;

                hexagon.Id = Guid.NewGuid().ToString();
                hexagon.View.HoldAvailable = true;
                
                hexagon.View.ClearOnClick();
                hexagon.View.SetTransparency(1f);
                hexagon.View.SetLayer(GroundLayer);
                hexagon.View.SetSelection(SelectionView.SelectionType.Disabled);
                hexagon.View.DisplayLightning();
                
                _hexagonPreviewPool.Del(selClickedEntity);

                RandomizeDecorations(ref hexagon);
                
                if (!_positionView.ContainsKey(hexagon.Position))
                {
                    _positionView[hexagon.Position] = new List<HexagonView>();
                }
                
                _positionView[hexagon.Position].Add(hexagon.View);

                if (_positionView[hexagon.Position].Count() > 1)
                {
                    foreach (var hexagonView in _positionView[hexagon.Position])
                    {
                        hexagonView.ToggleDecorations(false);
                    }
                }
                
                int gridUpdatedEvent = _world.NewEntity();
                _gridUpdatedPool.Add(gridUpdatedEvent);
                
                _incomeViewPool.AnimateIncomeSources(hexagon.Position, hexagon.HexagonPrefab.AdjacencyCalculator.CalculateIncomeSources(_world, hexagon.Position), hexagonIncome.FyreIncome);
            }
            
            _acceptDeclineButtonsView.Toggle(false);
            HapticFeedback.TriggerHapticFeedback(HapticFeedback.NotificationType.Success);
        }

        private void RandomizeDecorations(ref Hexagon hexagon)
        {
            if (Random.value > hexagon.HexagonPrefab.DecorationAppearChance)
            {
                hexagon.DecorationID = -1;
                return;
            }
            
            // Randomize background decoration based on chance
            if (hexagon.HexagonPrefab.BackgroundSprites.Count > 0)
            {
                Sprite selectedBackground = GetRandomDecoration(hexagon.HexagonPrefab.BackgroundSprites, out int index);
                
                hexagon.DecorationID = index;
                
                if (selectedBackground != null)
                {
                    hexagon.View.SetBackgroundDecoration(selectedBackground);
                }
            }
        }

        private void LoadDecorations(ref Hexagon hexagon)
        {
            if (hexagon.HexagonPrefab.BackgroundSprites.Count <= hexagon.DecorationID)
            {
                return;
            }

            if (hexagon.DecorationID == -1)
            {
                return;
            }

            if (hexagon.DecorationID == -2)
            {
                RandomizeDecorations(ref hexagon);
                return;
            }
            
            hexagon.View.SetBackgroundDecoration(hexagon.HexagonPrefab.BackgroundSprites[hexagon.DecorationID].Decoration);
        }

        private Sprite GetRandomDecoration(List<HexagonPrefab.DecorationChance> decorationChances, out int index)
        {
            index = 0;
            
            // Calculate the total weight of all decorations
            float totalWeight = 0f;
            foreach (var decorationChance in decorationChances)
            {
                totalWeight += decorationChance.Chance;
            }

            // If total weight is 0, no decoration can be selected
            if (totalWeight == 0f)
            {
                return null;
            }

            // Generate a random value within the total weight
            float randomValue = Random.Range(0f, totalWeight);
            float currentSum = 0f;

            foreach (var decorationChance in decorationChances)
            {
                // Skip decorations with 0 chance
                if (decorationChance.Chance == 0f)
                {
                    continue;
                }

                currentSum += decorationChance.Chance;
                if (randomValue <= currentSum)
                {
                    index = decorationChances.IndexOf(decorationChance);
                    return decorationChance.Decoration;
                }
            }

            return null; // In case no decoration is selected, although this should rarely happen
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
                hexagon.View = _mapView.InstantiateHexagon(LogicalToReal(serializableHexagon.Position, false));
                
                hexagon.View.Initialize(hexagonPrefab.Sprite, hexagonPrefab.name);
                hexagon.HexagonPrefab = hexagonPrefab;
                hexagon.Position = serializableHexagon.Position;
                hexagon.Id = Guid.NewGuid().ToString();
                hexagon.View.HoldAvailable = true;
                hexagon.View.SetSelection(SelectionView.SelectionType.Disabled);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(serializableHexagonEntity);
                hexagon.View.transform.position += Vector3.forward * hexagonPrefab.Layer;
                hexagon.DecorationID = serializableHexagon.DecorationID;
                
                LoadDecorations(ref hexagon);
                
                if (!_positionView.ContainsKey(serializableHexagon.Position))
                {
                    _positionView[serializableHexagon.Position] = new List<HexagonView>();
                }
                
                _positionView[serializableHexagon.Position].Add(hexagon.View);

                if (_positionView[serializableHexagon.Position].Count() > 1)
                {
                    foreach (var hexagonView in _positionView[serializableHexagon.Position])
                    {
                        hexagonView.ToggleDecorations(false);
                    }
                }
            }
        }
        
        public Vector2 LogicalToReal(Vector2Int logicalCoord, bool center)
        {
            Vector3 result = new Vector2(logicalCoord.x * _mapConfig.OffsetX, logicalCoord.y * _mapConfig.OffsetY);
            
            if (center)
            {
                result.y += _mapConfig.OffsetY * 1.5f;
            }

            return result;
        }
    }
}