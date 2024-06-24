using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Infrastructure;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
	public class MapInitializationSystem : IEcsInitSystem
	{
		private readonly IMapService _mapService;
		private readonly MapView _mapView;
		private EcsWorldInject _ecsWorld = default;
		private readonly EcsPoolInject<Hexagon> _hexPool = default;

		public MapInitializationSystem(
			IMapService mapService,
			MapView mapView
			)
		{
			_mapService = mapService;
			_mapView = mapView;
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
				hex.Position = new Vector2Int(hexagon.Coordinates[0], hexagon.Coordinates[1] * -1);
				_mapView.InstantiateHexagon(new Vector2((float)(hexagon.Coordinates[0] * 0.9), (float)(hexagon.Coordinates[1] * -1.65)));
			}
		}
	}
}