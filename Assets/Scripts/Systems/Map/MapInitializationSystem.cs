using System;
using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.Utils;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
	public class MapInitializationSystem : IEcsInitSystem
	{
		private const int StatueLayerOrder = 20;
		private readonly IMapService _mapService;
		private readonly MapView _mapView;
		private readonly MapConfig _mapConfig;
		private readonly List<BiomeAssets> _biomeAssets;
		private readonly EcsWorldInject _ecsWorld = default;
		private readonly EcsPoolInject<Hexagon> _hexPool = default;

		public MapInitializationSystem(
			IMapService mapService,
			MapView mapView,
			BiomeAssetsSO biomeAssets,
			MapConfig mapConfig
			)
		{
			_mapService = mapService;
			_mapView = mapView;
			_biomeAssets = biomeAssets.biomes.ToList();
			_mapConfig = mapConfig;
		}
		
		public void Init(IEcsSystems systems)
		{
			//MapHexagonsToEntities();
		}

		private void MapHexagonsToEntities()
		{
			foreach (var hexagon in _mapService.Hexagons)
			{
				var hexEntity = _ecsWorld.Value.NewEntity();
				ref var hex = ref _hexPool.Value.Add(hexEntity);

				var hexagonViewScript = hexagon.Type == BiomeType.Statue ? SetupStatue(hexagon) : SetupUnderlay(hexagon);
				
				hex.Id = hexagon.Id;
				hex.View = hexagonViewScript;
				hex.Position = new Vector2Int(hexagon.Coordinates[0], hexagon.Coordinates[1]);
				hex.Type = hexagon.Type;
				hex.HexagonDto = hexagon;
			}
		}

		private HexagonView SetupStatue(HexagonDTO hexagon)
		{
			var hexPosition = CalculatePosition(hexagon);
			var hexView = _mapView.InstantiateStatue(hexPosition);
			var hexagonViewScript = hexView.GetComponent<HexagonView>();
			return hexagonViewScript;
		}

		private HexagonView SetupUnderlay(HexagonDTO hexagon)
		{
			var hexPosition = CalculatePosition(hexagon);
			var hexView = _mapView.InstantiateHexagon(hexPosition);
			var hexagonViewScript = hexView.GetComponent<HexagonView>();
			var biome = MapUtils.FindBiomeByType(hexagon.Type, _biomeAssets);
			var hexSprite = GetHexAsset(hexagon.Coordinates, biome.GroundAssets);
			hexagonViewScript.SetBackground(hexSprite);
			return hexagonViewScript;
		}

		private Vector2 CalculatePosition(HexagonDTO hexagon)
		{
			return new Vector2(hexagon.Coordinates[0] * _mapConfig.OffsetX, hexagon.Coordinates[1] * _mapConfig.OffsetY);
		}

		private Sprite GetHexAsset(int[] position, Sprite[] assets)
		{
			var seed = (position[0] + 1) * (position[1] + 1);
			var index = Convert.ToInt16(Mathf.Floor((float)seed % assets.Length));
			return assets[index];
		}
	}
}