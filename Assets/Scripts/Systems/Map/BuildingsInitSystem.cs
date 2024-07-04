using System;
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
	public class BuildingsInitSystem : IEcsInitSystem
	{
		private readonly IMapService _mapService;
		private readonly MapView _mapView;
		private readonly MapConfig _mapConfig;
		private readonly List<BiomeAssets> _biomeAssets;
		private EcsFilter _hexagonFilter;
		private EcsPool<MapBounds> _mapBoundsPool;
		private EcsPool<Hexagon> _hexagonPool;
		private EcsPool<Population> _populationPool;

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
			_hexagonPool = world.GetPool<Hexagon>();

			_hexagonFilter = world.Filter<Hexagon>().End();
			
			foreach(var hexagonEntity in _hexagonFilter)
			{
				ref Hexagon hex = ref _hexagonPool.Get(hexagonEntity);
				var hexDto = _mapService.FindHex(hex.Id);
				if (hexDto.Type != BiomeType.Mountains)
				{
					var spawnPoints = hex.View.BuildingsSpawnPoints;
					var biome = MapUtils.FindBiomeByType(hexDto.Type, _biomeAssets);
					var assetsSet = biome.SpawnAssets.ToList().Find(spawnAsset => spawnAsset.Level == hexDto.Level);
					var asset = GetBuildingAsset(hexDto.Coordinates, hexDto.Type, hexDto.Seed, assetsSet.Assets);
					var spawnPoint = GetSpawnPoint(hexDto.Coordinates, hexDto.Seed, spawnPoints);
					hex.View.SpawnMapAsset(spawnPoint.transform.position, asset, "building");
					// ref Population population = ref _populationPool.Get(hexagonEntity);
				}
			}
		}

		private Sprite GetBuildingAsset(byte[] position, BiomeType type, byte dtoSeed, Sprite[] assets)
		{
			var seed = (position[0] + 1) * (position[1] + 1) * (int)type * dtoSeed;
			var index = Convert.ToInt16(Mathf.Floor((float)seed % assets.Length));
			Debug.Log("GetBuildingAsset = " + index);
			return assets[index];
		}
		
		private GameObject GetSpawnPoint(byte[] position, byte dtoSeed, GameObject[] spawnPoints)
		{
			var seed = (position[0] + 1) * (position[1] + 1) * dtoSeed;
			var index = Convert.ToInt16(Mathf.Floor((float)seed % spawnPoints.Length));
			Debug.Log("GetSpawnPoint = " + index);
			return spawnPoints[index];
		}
	}
}