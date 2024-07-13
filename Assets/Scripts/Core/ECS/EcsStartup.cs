using System;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Leopotam.EcsLite.ExtendedSystems;
using SevenBoldPencil.EasyEvents;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Systems;
using Zenject;

namespace Tonarchy.MiniGame.Core.ECS
{
	public class EcsStartup : IInitializable, ITickable, IDisposable
	{
		private EcsWorld _world;
		private EcsSystems _systems;
		
		private readonly PauseDetector _pauseDetector;
		private readonly SystemFactory _systemFactory;

		public EcsStartup(PauseDetector pauseDetector, SystemFactory systemFactory)
		{
			_systemFactory = systemFactory;
			_pauseDetector = pauseDetector;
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
				.Add(_systemFactory.Create<MapInitializationSystem>())
				.Add(_systemFactory.Create<LevelInitializeSystem>())
				.Add(_systemFactory.Create<HeroesInitializeSystem>())
				.Add(_systemFactory.Create<InitializeWalletSystem>())
				.Add(_systemFactory.Create<GetSubjectsToAoInitializeSystem>())
				.Add(_systemFactory.Create<GetMaxAOPerHexLvlInitializeSystem>())
				.Add(_systemFactory.Create<GetAOIncomeCoefficientSystem>())
				.Add(_systemFactory.Create<StatsInitializeSystem>())
				.Add(_systemFactory.Create<AOToLvlUpInitializeSystem>())
				.Add(_systemFactory.Create<MapBoundsInitializeSystem>())
				.Add(_systemFactory.Create<HexFogInitializeSystem>())
				.Add(_systemFactory.Create<ClickInitializeSystem>())
				.Add(_systemFactory.Create<BuildingsInitSystem>())
				.Add(_systemFactory.Create<InitializeAOComponentsSystem>())
				.Add(_systemFactory.Create<GetFilthCooldownSystem>())

				.Add(_systemFactory.Create<CameraInitiateSystem>())
				.Add(_systemFactory.Create<CameraFocusOffsetSystem>())
				.Add(_systemFactory.Create<CameraCentralizeSystem>())

				.Add(_systemFactory.Create<LoadSystem>())
				.Add(_systemFactory.Create<FogLoadSystem>())
				.Add(_systemFactory.Create<PopulationLoadSystem>())

				.Add(_systemFactory.Create<ApplyFogAfterPauseSystem>())
				.Add(_systemFactory.Create<ApplyPopulationAfterPauseSystem>())

				.Add(_systemFactory.Create<FingerPinchSystem>())
				.Add(_systemFactory.Create<PinchDragDifferenceSystem>())
				.Add(_systemFactory.Create<FingerZoomSystem>())
				.Add(_systemFactory.Create<FingerDragSystem>())

				.Add(_systemFactory.Create<RaiseHexClearLevelSystem>())
				.Add(_systemFactory.Create<SetFogCooldownSystem>())
				.Add(_systemFactory.Create<PopulationInitializeSystem>())

				.Add(_systemFactory.Create<AnimateHexClickSystem>())
				.Add(_systemFactory.Create<AnimateClickProgressSystem>())
				.Add(_systemFactory.Create<HexSelectionOnClickSystem>())

				.Add(_systemFactory.Create<ApplyHeroStatsSystem>())
				.Add(_systemFactory.Create<MonitorHeroVivacitySystem>())
				.Add(_systemFactory.Create<MonitorUnavailableHeroes>())
				.Add(_systemFactory.Create<UpdateHeroListsView>())

				.Add(_systemFactory.Create<FogGrowthSystem>())
				.Add(_systemFactory.Create<UpdateFogTransparency>())

				.Add(_systemFactory.Create<PopulationGrowthSystem>())
				.Add(_systemFactory.Create<PopulationCountDisplaySystem>())

				.Add(_systemFactory.Create<HexUnfocusSystem>())
				.Add(_systemFactory.Create<CameraUnfocusSystem>())
				.Add(_systemFactory.Create<CameraFocusSystem>())

				.Add(_systemFactory.Create<UpdateHeroView>())
				.Add(_systemFactory.Create<UpdaLevelUpButtonTextSystem>())
				
				.Add(_systemFactory.Create<BuildingsUpdateSystem>())

				.Add(_systemFactory.Create<PopulationIncomeDisplaySystem>())
				.Add(_systemFactory.Create<FogIncomeDisplaySystem>())

				.Add(_systemFactory.Create<UpdateCooldownSystem>())

				.Add(_systemFactory.Create<CollectAoCurrencyByClickSystem>())
				.Add(_systemFactory.Create<AOIncomeFromSubjectsSystem>())
				.Add(_systemFactory.Create<DisplayCurrencyOnHexSystem>())
				.Add(_systemFactory.Create<DisplayAOWalletSystem>())
				.Add(_systemFactory.Create<LevelUpHexagonSystem>())
				
				.Add(_systemFactory.Create<DisplayAOIncomeSystem>())

				.Add(_systemFactory.Create<UpdateDTOInfo>())
				.Add(_systemFactory.Create<SaveSystem>())
				
				.DelHere<Clicked>()
				.DelHere<Held>()
				.DelHere<FogChanged>()
				.DelHere<AverageFog>()
				.DelHere<HeroLocationChanged>()
				.DelHere<HexLevelUpdated>()
				.DelHere<PopulationChanged>()
				.DelHere<LastAOIncome>()
				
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