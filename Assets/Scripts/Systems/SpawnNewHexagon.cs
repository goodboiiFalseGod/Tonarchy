using System;
using System.Collections.Generic;
using System.Linq;
using Components;
using DG.Tweening;
using Leopotam.EcsLite;
using TMPro;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Console;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Tonarchy.MiniGame.Systems
{
    public class SpawnNewHexagon : IEcsInitSystem
    {
        private const int GroundLayer = 0;
        private readonly MapConfig _mapConfig;
        private readonly MapView _mapView;
        private readonly AOAdjencyView _aoAdjencyView;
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

        public SpawnNewHexagon(MapConfig mapConfig, MapView mapView, IncomesSettings incomesSettings, AOAdjencyView aoAdjencyView, AcceptDeclineButtonsView acceptDeclineButtonsView)
        {
            _mapConfig = mapConfig;
            _mapView = mapView;
            _incomesSettings = incomesSettings;
            _aoAdjencyView = aoAdjencyView;
            _acceptDeclineButtonsView = acceptDeclineButtonsView;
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
            
            _selectedClickedFilter = _world.Filter<HexagonPreview>().Inc<Selected>().End();

            _acceptDeclineButtonsView.AcceptClicked += SpawnHexagon;

            CreateStatue();
            
            try
            {
                Load();
            }
            catch (Exception E)
            {
                ConsoleCommands.DeleteSave();
            }

        }
        
        private void CreateStatue()
        {
            int newHexagonEntity = _world.NewEntity();
            ref Hexagon hexagon = ref _hexagonPool.Add(newHexagonEntity);
            hexagon.Position = new Vector2Int(0, 0);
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

                AoIncomeView aoIncomeView = hexagon.View.AOIncomeView;
                hexagonIncome.IncomeValue = Mathf.Clamp(hexagonPreview.Prefab.AdjacencyCalculator.CalculateAdditionalIncome(_world, hexagon.Position), 0, float.MaxValue) ;
                float incomeValue = hexagonIncome.IncomeValue;
                aoIncomeView.SetValue(incomeValue);

                if (tags.TagList.Contains("Building"))
                {
                    ref FyreCurrency fyreCurrency = ref _fyreCurrencyPool.Add(newHexagonEntity);
                    fyreCurrency.Currency = 0;
                    fyreCurrency.NextIncomeTime = DateTime.Now.AddSeconds(_incomesSettings.FyreIncomeTime);
                    hexagonIncome.FyreIncome = true;
                    aoIncomeView.transform.position += Vector3.up;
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

                AnimateIncome(hexagon.HexagonPrefab.AdjacencyCalculator.CalculateIncomeSources(_world, hexagon.Position), hexagon.Position, hexagonPreview.Fyre);
                
                _hexagonPreviewPool.Del(selClickedEntity);

                RandomizeDecorations(ref hexagon);
                
                int gridUpdatedEvent = _world.NewEntity();
                _gridUpdatedPool.Add(gridUpdatedEvent);
            }
            
            _acceptDeclineButtonsView.Toggle(false);
        }

private void RandomizeDecorations(ref Hexagon hexagon)
{
    if (Random.value > hexagon.HexagonPrefab.DecorationAppearChance)
    {
        return;
    }
    
    // Randomize background decoration based on chance
    if (hexagon.HexagonPrefab.BackgroundSprites.Count > 0)
    {
        Sprite selectedBackground = GetRandomDecoration(hexagon.HexagonPrefab.BackgroundSprites);
        if (selectedBackground != null)
        {
            hexagon.View.SetBackgroundDecoration(selectedBackground);
        }
    }
}

private Sprite GetRandomDecoration(List<HexagonPrefab.DecorationChance> decorationChances)
{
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
                hexagon.AppearanceModifier = serializableHexagon.AppearanceModifier;
                hexagon.Id = serializableHexagon.Id;
                hexagon.View.HoldAvailable = true;
                hexagon.View.SetSelection(SelectionView.SelectionType.Disabled);
                ref HexagonIncome hexagonIncome = ref _aoIncomePool.Get(serializableHexagonEntity);
                hexagon.View.AOIncomeView.SetValue(hexagonIncome.IncomeValue);
                hexagon.View.transform.position += Vector3.forward * hexagonPrefab.Layer;

                if (hexagonIncome.FyreIncome)
                {
                    hexagon.View.AOIncomeView.transform.position += Vector3.up;
                }
                
                RandomizeDecorations(ref hexagon);
            }
        }

        private void AnimateIncome(Dictionary<Vector2Int, float> incomeSources, Vector2Int originPosition, bool fyre)
        {
            string value = string.Empty;
            
            if (fyre)
            {
                value = "<sprite=\"EmojiOne\" name=\"Fire\"> ";
            }
            else
            {
                value = "<sprite=\"EmojiOne\" name=\"AO\"> ";
            }
            
            if (incomeSources.ContainsKey(originPosition) && incomeSources.Count <= 1)
            {
                return;
            }
            
            Vector3 worldPos = LogicalToReal(originPosition, false);
            worldPos = new Vector3(worldPos.x, worldPos.y, -5);
            worldPos.y += _mapConfig.OffsetY * 1.5f;
            
            float totalIncome = 0f;
            
            foreach (var source in incomeSources)
            {
                Vector2 realPosition = LogicalToReal(source.Key, true);
                Vector3 worldPosition = new Vector3(realPosition.x, realPosition.y, -5);
                
                GameObject textObject = new GameObject("IncomeText");
                TextMeshPro textMesh = textObject.AddComponent<TextMeshPro>();
                
                textMesh.transform.position = worldPosition;
                textMesh.text = source.Value.ToString("F2") + value;
                textMesh.fontSize = 5;
                textMesh.alignment = TextAlignmentOptions.Center;
                
                textMesh.color = Color.yellow;
                
                totalIncome += source.Value;
                
                textMesh.transform.DOMove(worldPos, 1.0f)
                    .SetEase(Ease.InOutQuad)
                    .OnComplete(() => textObject.gameObject.SetActive(false));
            }
            
            GameObject totalTextObject = new GameObject("TotalIncomeText");
            TextMeshPro totalTextMesh = totalTextObject.AddComponent<TextMeshPro>();
            
            totalTextMesh.transform.position = worldPos;
            totalTextMesh.text = totalIncome.ToString("F2") + value; 
            totalTextMesh.fontSize = 5; 
            totalTextMesh.alignment = TextAlignmentOptions.Center; 
            
            totalTextMesh.color = Color.green;
            
            totalTextMesh.gameObject.SetActive(false);
            
            DOVirtual.DelayedCall(1.0f, () => totalTextMesh.gameObject.SetActive(true));
            DOVirtual.DelayedCall(2.0f,
                () => totalTextMesh.gameObject.SetActive(false));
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