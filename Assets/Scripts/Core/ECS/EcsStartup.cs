using System;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Systems;
using Zenject;

namespace Tonarchy.MiniGame.Core.ECS
{
	public class EcsStartup : IInitializable, ITickable, IDisposable
	{
		private EcsWorld _world;
		private EcsSystems _systems;
		
		private readonly MapInitializationSystem _mapInitializationSystem;
		private readonly FingerPinchSystem _fingerPinchSystem;
		private readonly FingerZoomSystem _fingerZoomSystem;
		private readonly FingerDragSystem _fingerDragSystem;
		private readonly CameraInitiateSystem _cameraInitiateSystem;
		private readonly PinchDragDifferenceSystem _pinchDragDifferenceSystem;
		private readonly MapBoundsInitializeSystem _mapBoundsInitializeSystem;
		private readonly ClickInitializeSystem _clickInitializeSystem;
		private readonly AnimateHexClickSystem _animateHexClick;
		private readonly ClearClickedSystem _clearClicked;
		private readonly HexHealthInitializeSystem _hexHeathInitialize;
		private readonly RaiseHexClearLevelSystem _raiseHexClearLevel;
		private readonly UpdateFogTransparency _changeFogTransparency;
		private readonly HealthAnimHexClickSystem _healthAnimHexClick;
		private readonly CameraCentralizeSystem _cameraCentralizeSystem;
		private readonly HexSelectionOnClickSystem _hexSelectionOnClickSystem;
		private readonly ClearHealthChangedSystem _clearHealthChangedSystem;
		private readonly SetFogCooldownSystem _setFogCooldownSystem;
		private readonly UpdateCooldownSystem _updateCooldownSystem;
		private readonly FogGrowthSystem _fogGrowthSystem;
		private readonly PopGrowthSystem _popGrowthSystem;
		private readonly PopInitializeSystem _popInitializeSystem;
		private readonly PopCountDisplaySystem _popCounterDisplaySystem;

        public EcsStartup(MapInitializationSystem mapInitializationSystem, 
            FingerPinchSystem fingerPinchSystem,
            FingerZoomSystem fingerZoomSystem,
            FingerDragSystem fingerDragSystem,
            CameraInitiateSystem cameraInitiateSystem,
            PinchDragDifferenceSystem pinchDragDifferenceSystem,
            MapBoundsInitializeSystem mapBoundsInitializeSystem,
            ClickInitializeSystem clickInitializeSystem,
            AnimateHexClickSystem animateHexClick,
            ClearClickedSystem clearClicked,
            HexHealthInitializeSystem hexHealthInitialize,
            RaiseHexClearLevelSystem raiseHexClearLevelSystem,
            UpdateFogTransparency changeFogTransparency,
            HealthAnimHexClickSystem healthAnimHexClickSystem,
            CameraCentralizeSystem cameraCentralizeSystem,
            HexSelectionOnClickSystem hexSelectionOnClickSystem,
            ClearHealthChangedSystem clearHealthChangedSystem,
            FogGrowthSystem fogGrowthSystem,
            UpdateCooldownSystem updateCooldownSystem,
            SetFogCooldownSystem setFogCooldownSystem,
            PopGrowthSystem popGrowthSystem,
            PopInitializeSystem popInitializeSystem
,
            PopCountDisplaySystem popCounterDisplaySystem)
        {
            _mapInitializationSystem = mapInitializationSystem;
            _fingerPinchSystem = fingerPinchSystem;
            _fingerZoomSystem = fingerZoomSystem;
            _fingerDragSystem = fingerDragSystem;
            _cameraInitiateSystem = cameraInitiateSystem;
            _pinchDragDifferenceSystem = pinchDragDifferenceSystem;
            _mapBoundsInitializeSystem = mapBoundsInitializeSystem;
            _clickInitializeSystem = clickInitializeSystem;
            _animateHexClick = animateHexClick;
            _clearClicked = clearClicked;
            _hexHeathInitialize = hexHealthInitialize;
            _raiseHexClearLevel = raiseHexClearLevelSystem;
            _changeFogTransparency = changeFogTransparency;
            _healthAnimHexClick = healthAnimHexClickSystem;
            _cameraCentralizeSystem = cameraCentralizeSystem;
            _hexSelectionOnClickSystem = hexSelectionOnClickSystem;
            _clearHealthChangedSystem = clearHealthChangedSystem;
            _setFogCooldownSystem = setFogCooldownSystem;
            _updateCooldownSystem = updateCooldownSystem;
            _fogGrowthSystem = fogGrowthSystem;
            _popGrowthSystem = popGrowthSystem;
            _popInitializeSystem = popInitializeSystem;
            _popCounterDisplaySystem = popCounterDisplaySystem;
        }

        public void Initialize()
		{
			_world = new EcsWorld();
			_systems = new EcsSystems(_world);

			_systems
				.Add(_mapInitializationSystem)
				.Add(_mapBoundsInitializeSystem)
				.Add(_hexHeathInitialize)
				.Add(_cameraInitiateSystem)
				.Add(_clickInitializeSystem)

				.Add(_cameraCentralizeSystem)

				.Add(_fingerPinchSystem)
				.Add(_pinchDragDifferenceSystem)
				.Add(_fingerZoomSystem)
				.Add(_fingerDragSystem)

				.Add(_raiseHexClearLevel)
				.Add(_setFogCooldownSystem)
				.Add(_popInitializeSystem)

				.Add(_animateHexClick)
				.Add(_healthAnimHexClick)
				.Add(_hexSelectionOnClickSystem)

				.Add(_fogGrowthSystem)
                .Add(_changeFogTransparency)

				.Add(_popGrowthSystem)
				.Add(_popCounterDisplaySystem)

                .Add(_clearClicked)
				.Add(_clearHealthChangedSystem)
				.Add(_updateCooldownSystem)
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