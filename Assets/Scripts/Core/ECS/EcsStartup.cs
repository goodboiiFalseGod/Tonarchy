using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Leopotam.EcsLite.ExtendedSystems;
using SevenBoldPencil.EasyEvents;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Systems;
using UnityEngine;
using Zenject;

namespace Tonarchy.MiniGame.Core.ECS
{
    public class EcsStartup : MonoBehaviour
    {
        private EcsWorld _world;
        private EcsSystems _systems;

        private PauseDetector _pauseDetector;
        private SystemFactory _systemFactory;

        [Inject]
        private void Construct(PauseDetector pauseDetector, SystemFactory systemFactory)
        {
            _systemFactory = systemFactory;
            _pauseDetector = pauseDetector;
        }

        private void Awake()
        {
            SharedData sharedData = new() { EventsBus = new EventsBus() };

            _world = new EcsWorld();

            _pauseDetector.ApplicationPaused += paused =>
                sharedData.EventsBus.NewEventSingleton<ApplicationPaused>().Paused = paused;

            _systems = new EcsSystems(_world, sharedData);

            _systems
                .Add(_systemFactory.Create<HttpApiTest>())
                .Add(_systemFactory.Create<InitializePrefabsListSystem>())
                .Add(_systemFactory.Create<LoadSystem>())
                .Add(_systemFactory.Create<CalculationNewPackSystem>())
                .Add(_systemFactory.Create<DeckInitializer>())
                .Add(_systemFactory.Create<CameraInitiateSystem>())
                .Add(_systemFactory.Create<CameraFocusOffsetSystem>())
                .Add(_systemFactory.Create<CameraCentralizeSystem>())
                .Add(_systemFactory.Create<SpawnNewHexagon>())
                .Add(_systemFactory.Create<CalculateAOIncomeSystem>())
                .Add(_systemFactory.Create<GridInitializeSystem>())
                .Add(_systemFactory.Create<FingerPinchSystem>())
                .Add(_systemFactory.Create<FingerZoomSystem>())
                .Add(_systemFactory.Create<FingerDragSystem>())
                .Add(_systemFactory.Create<HexSelectionOnClickSystem>())
                .Add(_systemFactory.Create<DeleteHexagonOnHeld>())
                .Add(_systemFactory.Create<SelectHexagonPreview>())
                .Add(_systemFactory.Create<HexagonClickInitializeSystem>())
                .Add(_systemFactory.Create<HexagonPreviwClickInitializeSystem>())
                .Add(_systemFactory.Create<DisplayAOSum>())
                .Add(_systemFactory.Create<DisplayIncomeSourcesSystem>())
                .Add(_systemFactory.Create<IncreaseFyreSystem>())
                .Add(_systemFactory.Create<AddDrawsFromTimeSystem>())
                .Add(_systemFactory.Create<UpdateAORecordSystem>())
                .Add(_systemFactory.Create<MergeIncomeSystem>())
                .Add(_systemFactory.Create<ClaimModalSystem>())
                .Add(_systemFactory.Create<CollectFyreByClick>())
                .Add(_systemFactory.Create<DrawHexagonButtonClickInitialize>())
                .Add(_systemFactory.Create<RewardMaxAchievedAoRecord>())
                .Add(_systemFactory.Create<SaveSystem>())
                .DelHere<Clicked>()
                .DelHere<Held>()
                .DelHere<FogChanged>()
                .DelHere<AverageFog>()
                .DelHere<HeroLocationChanged>()
                .DelHere<HexLevelUpdated>()
                .DelHere<PopulationChanged>()
                .DelHere<LastAOIncome>()
                .DelHere<New>()
                .DelHere<ClaimModalOpened>()
                .Add(
                    sharedData.EventsBus.GetDestroyEventsSystem().IncSingleton<ApplicationPaused>()
                )
                #region DisabledSystems

                //.Add(_systemFactory.Create<BuildingsInitSystem>())
                //.Add(_systemFactory.Create<InitializeWalletSystem>())
                // .Add(_systemFactory.Create<LevelInitializeSystem>())
                // .Add(_systemFactory.Create<HeroesInitializeSystem>())
                // .Add(_systemFactory.Create<FogInitializeSystem>())
                // .Add(_systemFactory.Create<InitializeDirtyHexagonsSystem>())
                // .Add(_systemFactory.Create<PopulationInitializeSystem>())
                // .Add(_systemFactory.Create<ApplyHeroStatsSystem>())
                // .Add(_systemFactory.Create<MonitorHeroVivacitySystem>())
                // .Add(_systemFactory.Create<MonitorUnavailableHeroes>())
                // .Add(_systemFactory.Create<UpdateHeroListsView>())
                // .Add(_systemFactory.Create<LoadSystem>())
                // .Add(_systemFactory.Create<FogLoadSystem>())
                // .Add(_systemFactory.Create<PopulationLoadSystem>())
                // .Add(_systemFactory.Create<IncomeLoadSystem>())
                // .Add(_systemFactory.Create<ApplyFogAfterPauseSystem>())
                // .Add(_systemFactory.Create<ApplyPopulationAfterPauseSystem>())
                // .Add(_systemFactory.Create<CalculateIncomeAfterPause>())
                // .Add(_systemFactory.Create<RaiseHexClearLevelSystem>())
                // .Add(_systemFactory.Create<SetFogCooldownSystem>())
                // .Add(_systemFactory.Create<AnimateHexClickSystem>())
                // .Add(_systemFactory.Create<AnimateClickProgressSystem>())
                // .Add(_systemFactory.Create<FogGrowthSystem>())
                // .Add(_systemFactory.Create<UpdateFogTransparency>())
                // .Add(_systemFactory.Create<PopulationGrowthSystem>())
                // .Add(_systemFactory.Create<PopulationCountDisplaySystem>())
                // .Add(_systemFactory.Create<HexUnfocusSystem>())
                // .Add(_systemFactory.Create<CameraUnfocusSystem>())
                // .Add(_systemFactory.Create<CameraFocusSystem>())
                // .Add(_systemFactory.Create<UpdateHeroView>())
                // .Add(_systemFactory.Create<UpdaLevelUpButtonTextSystem>())
                // .Add(_systemFactory.Create<BuildingsUpdateSystem>())
                // .Add(_systemFactory.Create<PopulationIncomeDisplaySystem>())
                // .Add(_systemFactory.Create<FogIncomeDisplaySystem>())
                // .Add(_systemFactory.Create<AOIncomeFromSubjectsSystem>())
                // .Add(_systemFactory.Create<LevelUpHexagonSystem>())
                // .Add(_systemFactory.Create<SaveSystem>())
                //.Add(_systemFactory.Create<UpdateCooldownSystem>())

                //.Add(_systemFactory.Create<CollectAoCurrencyByClickSystem>())
                //.Add(_systemFactory.Create<DisplayAOWalletSystem>())

                //.Add(_systemFactory.Create<DisplayReadyToCollectIcon>())
                //

                //.Add(_systemFactory.Create<SendHexagonsUpdatesSystem>())

                #endregion
#if UNITY_EDITOR
                .Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem())
#endif
                .Inject()
                .Init();
        }

        private void Update()
        {
            _systems.Run();
        }

        private void OnDestroy()
        {
            if (_systems == null)
                return;
            _systems.Destroy();
            _systems = null;
            _world.Destroy();
            _world = null;
        }
    }
}
