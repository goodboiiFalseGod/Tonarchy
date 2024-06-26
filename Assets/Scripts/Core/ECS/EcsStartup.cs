using System;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Systems;
using UnityEngine;
using Zenject;

namespace Tonarchy.MiniGame.Core.ECS
{
	public class EcsStartup : IInitializable, ITickable, IDisposable
	{
		private readonly MapInitializationSystem _mapInitializationSystem;
		private readonly FingerPinchSystem _fingerPinchSystem;
		private readonly FingerZoomSystem _fingerZoomSystem;
		private readonly FingerDragSystem _fingerDragSystem;
		private readonly CameraInitiateSystem _cameraInitiateSystem;
		private readonly PinchDragDifferenceSystem _pinchDragDifferenceSystem;
		private readonly MapBoundsInitializeSystem _mapBoundsInitializeSystem;
		private EcsWorld _world;
		private EcsSystems _systems;

		public EcsStartup(MapInitializationSystem mapInitializationSystem, 
			FingerPinchSystem fingerPinchSystem,
			FingerZoomSystem fingerZoomSystem,
			FingerDragSystem fingerDragSystem,
			CameraInitiateSystem cameraInitiateSystem,
			PinchDragDifferenceSystem pinchDragDifferenceSystem,
			MapBoundsInitializeSystem mapBoundsInitializeSystem)
		{
			_mapInitializationSystem = mapInitializationSystem;
			_fingerPinchSystem = fingerPinchSystem;
			_fingerZoomSystem = fingerZoomSystem;
			_fingerDragSystem = fingerDragSystem;
			_cameraInitiateSystem = cameraInitiateSystem;
            _pinchDragDifferenceSystem = pinchDragDifferenceSystem;
			_mapBoundsInitializeSystem = mapBoundsInitializeSystem;
			Debug.Log(_mapInitializationSystem);
		}

		public void Initialize()
		{
			_world = new EcsWorld();
			_systems = new EcsSystems(_world);

			_systems
				.Add(_mapInitializationSystem)
				.Add(_mapBoundsInitializeSystem)
				.Add(_cameraInitiateSystem)
				.Add(_fingerPinchSystem)
				.Add(_pinchDragDifferenceSystem)
                .Add(_fingerZoomSystem)
                .Add(_fingerDragSystem)
#if UNITY_EDITOR
                .Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem())
#endif
				.Inject()
				.Init();
		}

		public void Tick()
		{
			_systems.Run();
		}

		public void Dispose()
		{
			if (_systems != null) {
				_systems.Destroy ();
				_systems = null;
				_world.Destroy ();
				_world = null;
			}
		}
	}
}