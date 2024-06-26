using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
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
		private readonly IMapService _mapService;
		private readonly MapView _mapView;
		private readonly List<BiomeAssets> _biomeAssets;
		private readonly EcsWorldInject _ecsWorld = default;
		private readonly EcsPoolInject<Hexagon> _hexPool = default;

		public MapInitializationSystem(
			IMapService mapService,
			MapView mapView,
			BiomeAssetsSO biomeAssets
			)
		{
			_mapService = mapService;
			_mapView = mapView;
			_biomeAssets = biomeAssets.biomes.ToList();
		}
		
		public void Init(IEcsSystems systems)
		{
			MapHexagonsToEntities();
		}

		private void MapHexagonsToEntities()
		{
			foreach (var hexagon in _mapService.Hexagons)
			{
				var hexEntity = _ecsWorld.Value.NewEntity();
				ref var hex = ref _hexPool.Value.Add(hexEntity);
				var hexView = _mapView.InstantiateHexagon(new Vector2((float)(hexagon.Coordinates[0] * 0.96), (float)(hexagon.Coordinates[1] * -1.71)));
				var biome = MapUtils.FindBiomeByType(hexagon.Type, _biomeAssets);
				var hexagonViewScript = hexView.GetComponent<HexagonView>();
				hexagonViewScript.SetBackground(biome.GroundAssets[0]);
				hex.View = hexagonViewScript;
				hex.Position = new Vector2Int(hexagon.Coordinates[0], hexagon.Coordinates[1]);
			}
		}
	}
}