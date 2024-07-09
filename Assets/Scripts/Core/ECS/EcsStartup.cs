using System;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using SevenBoldPencil.EasyEvents;
using Tonarchy.MiniGame.Components;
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
		private readonly HexFogInitializeSystem _hexHeathInitialize;
		private readonly RaiseHexClearLevelSystem _raiseHexClearLevel;
		private readonly UpdateFogTransparency _changeFogTransparency;
		private readonly AnimateClickProgressSystem _fogAnimateHexClick;
		private readonly CameraCentralizeSystem _cameraCentralizeSystem;
		private readonly HexSelectionOnClickSystem _hexSelectionOnClickSystem;
		private readonly SetFogCooldownSystem _setFogCooldownSystem;
		private readonly UpdateCooldownSystem _updateCooldownSystem;
		private readonly FogGrowthSystem _fogGrowthSystem;
		private readonly PopulationGrowthSystem _populationGrowthSystem;
		private readonly PopulationInitializeSystem _populationInitializeSystem;
		private readonly PopulationCountDisplaySystem _populationCounterDisplaySystem;
		private readonly SaveSystem _saveSystem;
		private readonly LoadSystem _loadSystem;
		private readonly FogLoadSystem _fogLoadSystem;
		private readonly PopulationLoadSystem _populationLoadSystem;
		private readonly CameraFocusSystem _cameraFocusSystem;
		private readonly CameraFocusOffsetSystem _cameraFocusOffsetSystem;
		private readonly CameraUnfocusSystem _cameraUnfocusSystem;
		private readonly ApplyFogAfterPauseSystem _applyFogAfterPauseSystem;
		private readonly ApplyPopulationAfterPauseSystem _applyPopulationAfterPauseSystem;
		private readonly PauseDetector _pauseDetector;
		private readonly HeroesInitializeSystem _heroesInitialize;
		private readonly UpdateHeroView _updateHeroView;
		private readonly UpdateDTOInfo _updateDTOInfo;
		private readonly BuildingsInitSystem _buildingsInitSystem;
		private readonly FogIncomeDisplay _fogIncomeDisplay;
		private readonly PopulationIncomeDisplay _populationIncomeDisplay;
		private readonly HexUnfocusSystem _hexUnfocusSystem;
		private readonly StatsInitializeSystem _statsInitializeSystem;
		private readonly ApplyHeroStats _applyHeroStats;
		private readonly AOToLvlUpInitializeSystem _levelTableInitializeSystem;
		private readonly LevelInitializeSystem _levelInitializeSystem;
		private readonly LevelUpButtonText _updateLevelupButtonTextSystem;
		private readonly AOIncomeFromSubjectsSystem _aoIncomeFromSubjectsSystem;
		private readonly InitializeAOComponents _initializeAOComponents;
		private readonly GetSubjectsToAoInitializeSystem _getSubjectsToAoInitializeSystem;
		private readonly GetMaxAOPerHexLvlInitializeSystem _getMaxAOPerHexLvlInitializeSystem;
		private readonly DisplayCurrencyOnHexSystem _displayCurrencyOnHexSystem;
		private readonly CollectAoCurrencyByClick _collectAoCurrencyByClick;
		private readonly InitializeWallet _initializeWallet;
		private readonly DisplayAOCurrencyMain _displayAOCurrencyMain;
		private readonly LevelUpHexagon _levelUpHexagon;
		
		public EcsStartup(
			PauseDetector pauseDetector,
			MapInitializationSystem mapInitializationSystem,
			FingerPinchSystem fingerPinchSystem,
			FingerZoomSystem fingerZoomSystem,
			FingerDragSystem fingerDragSystem,
			CameraInitiateSystem cameraInitiateSystem,
			PinchDragDifferenceSystem pinchDragDifferenceSystem,
			MapBoundsInitializeSystem mapBoundsInitializeSystem,
			ClickInitializeSystem clickInitializeSystem,
			AnimateHexClickSystem animateHexClick,
			HexFogInitializeSystem hexHealthInitialize,
			RaiseHexClearLevelSystem raiseHexClearLevelSystem,
			UpdateFogTransparency changeFogTransparency,
			AnimateClickProgressSystem fogAnimateHexClickSystem,
			CameraCentralizeSystem cameraCentralizeSystem,
			HexSelectionOnClickSystem hexSelectionOnClickSystem,
			FogGrowthSystem fogGrowthSystem,
			UpdateCooldownSystem updateCooldownSystem,
			SetFogCooldownSystem setFogCooldownSystem,
			PopulationGrowthSystem populationGrowthSystem,
			PopulationInitializeSystem populationInitializeSystem,
			PopulationCountDisplaySystem populationCounterDisplaySystem,
			SaveSystem saveSystem,
			LoadSystem loadSystem,
			FogLoadSystem fogLoadSystem,
			PopulationLoadSystem populationLoadSystem,
			CameraFocusSystem cameraFocusSystem,
			CameraFocusOffsetSystem cameraFocusOffsetSystem,
			CameraUnfocusSystem cameraUnfocusSystme,
			ApplyFogAfterPauseSystem applyFogAfterPauseSystem,
			ApplyPopulationAfterPauseSystem applyPopulationAfterPauseSystem,
			HeroesInitializeSystem heroesInitialize,
			UpdateHeroView updateHeroView,
			UpdateDTOInfo updateDTOInfo,
			BuildingsInitSystem buildingsInitSystem,
			PopulationIncomeDisplay populationIncomeDisplay,
			FogIncomeDisplay fogIncomeDisplay,
			HexUnfocusSystem hexUnfocusSystem,
			StatsInitializeSystem statsInitializeSystem,
			ApplyHeroStats applyHeroStats,
			LevelInitializeSystem levelInitializeSystem,
			AOToLvlUpInitializeSystem levelTableInitializeSystem,
			LevelUpButtonText updateLevelupButtonText,
			AOIncomeFromSubjectsSystem aoIncomeFromSubjectsSystem,
			GetSubjectsToAoInitializeSystem getSubjectsToAoInitializeSystem,
			InitializeAOComponents initializeAOComponents,
			GetMaxAOPerHexLvlInitializeSystem getMaxAOPerHexLvlInitializeSystem,
			DisplayCurrencyOnHexSystem displayCurrencyOnHexSystem,
			CollectAoCurrencyByClick collectAoCurrencyByClick,
			InitializeWallet initializeWallet,
			DisplayAOCurrencyMain displayAOCurrencyMain,
			LevelUpHexagon levelUpHexagon
            )
        {
            _pauseDetector = pauseDetector;
            _applyPopulationAfterPauseSystem = applyPopulationAfterPauseSystem;
            _applyFogAfterPauseSystem = applyFogAfterPauseSystem;
            _mapInitializationSystem = mapInitializationSystem;
            _fingerPinchSystem = fingerPinchSystem;
            _fingerZoomSystem = fingerZoomSystem;
            _fingerDragSystem = fingerDragSystem;
            _cameraInitiateSystem = cameraInitiateSystem;
            _pinchDragDifferenceSystem = pinchDragDifferenceSystem;
            _mapBoundsInitializeSystem = mapBoundsInitializeSystem;
            _clickInitializeSystem = clickInitializeSystem;
            _animateHexClick = animateHexClick;
            _hexHeathInitialize = hexHealthInitialize;
            _raiseHexClearLevel = raiseHexClearLevelSystem;
            _changeFogTransparency = changeFogTransparency;
            _fogAnimateHexClick = fogAnimateHexClickSystem;
            _cameraCentralizeSystem = cameraCentralizeSystem;
            _hexSelectionOnClickSystem = hexSelectionOnClickSystem;
            _setFogCooldownSystem = setFogCooldownSystem;
            _updateCooldownSystem = updateCooldownSystem;
            _fogGrowthSystem = fogGrowthSystem;
            _populationGrowthSystem = populationGrowthSystem;
            _populationInitializeSystem = populationInitializeSystem;
            _populationCounterDisplaySystem = populationCounterDisplaySystem;
            _saveSystem = saveSystem;
            _loadSystem = loadSystem;
            _fogLoadSystem = fogLoadSystem;
            _populationLoadSystem = populationLoadSystem;
            _cameraFocusSystem = cameraFocusSystem;
            _cameraFocusOffsetSystem = cameraFocusOffsetSystem;
            _cameraUnfocusSystem = cameraUnfocusSystme;
            _heroesInitialize = heroesInitialize;
            _updateHeroView = updateHeroView;
			_updateDTOInfo = updateDTOInfo;
			_buildingsInitSystem = buildingsInitSystem;
			_populationIncomeDisplay = populationIncomeDisplay;
			_fogIncomeDisplay = fogIncomeDisplay;
			_hexUnfocusSystem = hexUnfocusSystem;
			_statsInitializeSystem = statsInitializeSystem;
			_applyHeroStats = applyHeroStats;
			_levelInitializeSystem = levelInitializeSystem;
			_updateLevelupButtonTextSystem = updateLevelupButtonText;
			_levelTableInitializeSystem = levelTableInitializeSystem;
			_aoIncomeFromSubjectsSystem = aoIncomeFromSubjectsSystem;
			_initializeAOComponents = initializeAOComponents;
			_getSubjectsToAoInitializeSystem = getSubjectsToAoInitializeSystem;
			_getMaxAOPerHexLvlInitializeSystem = getMaxAOPerHexLvlInitializeSystem;
			_displayCurrencyOnHexSystem = displayCurrencyOnHexSystem;
			_collectAoCurrencyByClick = collectAoCurrencyByClick;
			_initializeWallet = initializeWallet;
			_displayAOCurrencyMain = displayAOCurrencyMain;
			_levelUpHexagon = levelUpHexagon;
        }

        public void Initialize()
        {
	        
	        SharedData sharedData = new()
	        {
		        EventsBus = new EventsBus()
	        };
			
			_world = new EcsWorld();


			_pauseDetector.ApplicationPaused += paused =>
				sharedData.EventsBus.NewEventSingleton<ApplicationPaused>().Paused = paused;
			
			_systems = new EcsSystems(_world, sharedData);

			_systems
				.Add(_mapInitializationSystem)
				.Add(_initializeWallet)
				.Add(_levelInitializeSystem)
				.Add(_heroesInitialize)
				.Add(_getSubjectsToAoInitializeSystem)
				.Add(_getMaxAOPerHexLvlInitializeSystem)
				.Add(_statsInitializeSystem)
				.Add(_levelTableInitializeSystem)
				.Add(_mapBoundsInitializeSystem)
				.Add(_hexHeathInitialize)
				.Add(_clickInitializeSystem)
				.Add(_buildingsInitSystem)
				.Add(_initializeAOComponents)
				
				.Add(_cameraInitiateSystem)
				.Add(_cameraFocusOffsetSystem)
				.Add(_cameraCentralizeSystem)
				
				.Add(_loadSystem)
                .Add(_fogLoadSystem)
                .Add(_populationLoadSystem)
				
				.Add(_applyFogAfterPauseSystem)
				.Add(_applyPopulationAfterPauseSystem)

				.Add(_fingerPinchSystem)
				.Add(_pinchDragDifferenceSystem)
				.Add(_fingerZoomSystem)
				.Add(_fingerDragSystem)

				.Add(_raiseHexClearLevel)
				.Add(_setFogCooldownSystem)
				.Add(_populationInitializeSystem)

				.Add(_animateHexClick)
				.Add(_fogAnimateHexClick)
				.Add(_hexSelectionOnClickSystem)

				.Add(_applyHeroStats)
				
				.Add(_fogGrowthSystem)
                .Add(_changeFogTransparency)

				.Add(_populationGrowthSystem)
				.Add(_populationCounterDisplaySystem)

				.Add(_hexUnfocusSystem)
                .Add(_cameraUnfocusSystem)
                .Add(_cameraFocusSystem)

				.Add(_updateHeroView)
				.Add(_updateLevelupButtonTextSystem)

				.Add(_populationIncomeDisplay)
				.Add(_fogIncomeDisplay)

				.Add(_updateCooldownSystem)
				
				.Add(_collectAoCurrencyByClick)
				.Add(_aoIncomeFromSubjectsSystem)
				.Add(_displayCurrencyOnHexSystem)
				.Add(_displayAOCurrencyMain)
				.Add(_levelUpHexagon)
				
				.Add(_updateDTOInfo)
				.Add(_saveSystem)
				
				.Add(new CleanUpSystem<Clicked>())
				.Add(new CleanUpSystem<Held>())
				.Add(new CleanUpSystem<FogChanged>())
				.Add(new CleanUpSystem<AverageFog>())
				.Add(new CleanUpSystem<AvailableHeroClicked>())
				
				// .Add(_httpApiTest)
				
				.Add(sharedData.EventsBus.GetDestroyEventsSystem()
					.IncSingleton<ApplicationPaused>()
				)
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
			if (_systems == null) return;
			_systems.Destroy ();
			_systems = null;
			_world.Destroy ();
			_world = null;
		}
	}
}