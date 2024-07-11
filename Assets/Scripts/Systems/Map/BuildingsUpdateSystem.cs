using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.Utils;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
	public class BuildingsUpdateSystem : IEcsInitSystem, IEcsRunSystem
	{
		private const int BuildingMaxCount = 4;
		private readonly IMapService _mapService;
		private readonly List<BiomeAssets> _biomeAssets;
		private EcsFilter _hexagonFilter;
		private EcsFilter _updateHexLevelFilter;
		private EcsFilter _populationChangedFilter;
		private EcsPoolInject<Hexagon> _hexagonPool;
		private EcsPoolInject<Level> _levelPool;
		private EcsPoolInject<Population> _populationPool;
		private EcsPoolInject<Buildings> _buildingsPool = default;


		public BuildingsUpdateSystem(
			IMapService mapService,
			BiomeAssetsSO biomeAssets
			)
		{
			_mapService = mapService;
			_biomeAssets = biomeAssets.biomes.ToList();
		}
		
		public void Init(IEcsSystems systems)
		{
			EcsWorld world = systems.GetWorld();

			_updateHexLevelFilter = AddCommonIncludes(world.Filter<HexLevelUpdated>()).End();
			_populationChangedFilter = AddCommonIncludes(world.Filter<PopulationChanged>()).End();
		}

		public EcsWorld.Mask AddCommonIncludes(EcsWorld.Mask filter)
		{
			return filter
				.Inc<Hexagon>()
				.Inc<Buildings>()
				.Inc<Population>()
				.Inc<Level>();
		}
		
		public void Run(IEcsSystems systems)
		{
			foreach (var hexagon in _updateHexLevelFilter)
			{
				ChangeBuildings(hexagon);
			}
			
			foreach (var hexagon in _populationChangedFilter)
			{
				ChangeBuildings(hexagon);
			}
		}

		private void ChangeBuildings(int hexagonEntity)
		{
			ref var hexagon = ref _hexagonPool.Value.Get(hexagonEntity);
			ref var level = ref _levelPool.Value.Get(hexagonEntity);
			ref var population = ref _populationPool.Value.Get(hexagonEntity);
			ref var buildings = ref _buildingsPool.Value.Get(hexagonEntity);
			
			var hexDto = _mapService.FindHex(hexagon.Id);
			var spawnPoints = hexagon.View.BuildingsSpawnPoints;
			var biome = MapUtils.FindBiomeByType(hexDto.Type, _biomeAssets);
			var assetsSet = MapUtils.FindAssetsByLevel(level.Value, biome.SpawnAssets);
			var asset = assetsSet.Assets[buildings.Types[0]];
			var spawnPoint = spawnPoints[buildings.Order[0]];
			hexagon.View.SpawnMapAsset(spawnPoint.transform.position, asset, "building");
		}

		private void GetBuildingsCount(ref Level level)
		{
			
		}

		// private byte GetPopulationLevel()
		// {
		// 	
		// }
	}
}