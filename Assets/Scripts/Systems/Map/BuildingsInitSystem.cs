using System;
using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.Utils;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
	public class BuildingsInitSystem : IEcsInitSystem
	{
		private readonly IMapService _mapService;
		private readonly MapView _mapView;
		private readonly MapConfig _mapConfig;
		private readonly List<BiomeAssets> _biomeAssets;
		private EcsFilter _hexagonFilter;
		private EcsPool<MapBounds> _mapBoundsPool;
		private EcsPoolInject<Hexagon> _hexagonPool;
		private EcsPoolInject<Population> _populationPool;
		private EcsPoolInject<Buildings> _buildingsPool = default;
		private EcsPoolInject<HexLevelUpdated> _hexLevelUpdatePool = default;
		

		public BuildingsInitSystem(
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
			EcsWorld world = systems.GetWorld();
			_hexagonFilter = world.Filter<Hexagon>().End();
			
			foreach(var hexagonEntity in _hexagonFilter)
			{
				ref var hex = ref _hexagonPool.Value.Get(hexagonEntity);
				var hexDto = _mapService.FindHex(hex.Id);
				if (hexDto.Type != BiomeType.Mountains)
				{
					ref var buildings = ref _buildingsPool.Value.Add(hexagonEntity);
					var spawnPoints = hex.View.BuildingsSpawnPoints;
					buildings.Order = GenerateBuildingsOrder(hexDto.Coordinates, spawnPoints).ToArray();
					buildings.Types = buildings.Order.Reverse().ToArray();
					buildings.Places = hex.View.PresetBuildings().ToArray();
					
					_hexLevelUpdatePool.Value.Add(hexagonEntity);
				}
			}
		}

		private IEnumerable<byte> GenerateBuildingsOrder(byte[] position, GameObject[] spawnPoints)
		{
			var seed = Math.Pow(position[0] + 1, 2) * (position[1] + 3);
			for (byte i = 0; i < spawnPoints.Length ; i++)
			{
				yield return Convert.ToByte(Mathf.Floor((float)((seed + i) % spawnPoints.Length)));
			}
		}
	}
}