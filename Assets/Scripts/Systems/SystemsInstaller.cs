using Zenject;

namespace Tonarchy.MiniGame.Systems
{
	public class SystemsInstaller : Installer<SystemsInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<MapInitializationSystem>().AsSingle();
			Container.Bind<FingerPinchSystem>().AsSingle();
			Container.Bind<FingerDragSystem>().AsSingle();
			Container.Bind<FingerZoomSystem>().AsSingle();
			Container.Bind<CameraInitiateSystem>().AsSingle();
			Container.Bind<PinchDragDifferenceSystem>().AsSingle();
			Container.Bind<MapBoundsInitializeSystem>().AsSingle();
			Container.Bind<ClickInitializeSystem>().AsSingle();
			Container.Bind<AnimateHexClickSystem>().AsSingle();
			Container.Bind<HexFogInitializeSystem>().AsSingle();
			Container.Bind<RaiseHexClearLevelSystem>().AsSingle();
			Container.Bind<UpdateFogTransparency>().AsSingle();
			Container.Bind<AnimateClickProgressSystem>().AsSingle();
			Container.Bind<CameraCentralizeSystem>().AsSingle();
			Container.Bind<HexSelectionOnClickSystem>().AsSingle();
			Container.Bind<FogGrowthSystem>().AsSingle();
			Container.Bind<UpdateCooldownSystem>().AsSingle();
			Container.Bind<SetFogCooldownSystem>().AsSingle();
			Container.Bind<PopulationInitializeSystem>().AsSingle();
			Container.Bind<PopulationGrowthSystem>().AsSingle();
			Container.Bind<PopulationCountDisplaySystem>().AsSingle();
			Container.Bind<SaveSystem>().AsSingle();
			Container.Bind<LoadSystem>().AsSingle();
			Container.Bind<PopulationLoadSystem>().AsSingle();
			Container.Bind<FogLoadSystem>().AsSingle();
			Container.Bind<CameraFocusSystem>().AsSingle();
			Container.Bind<CameraFocusOffsetSystem>().AsSingle();
			Container.Bind<CameraUnfocusSystem>().AsSingle();
			Container.Bind<ApplyFogAfterPauseSystem>().AsSingle();
			Container.Bind<ApplyPopulationAfterPauseSystem>().AsSingle();
			Container.Bind<HeroesInitializeSystem>().AsSingle();
			Container.Bind<UpdateHeroView>().AsSingle();
			Container.Bind<UpdateDTOInfo>().AsSingle();
			Container.Bind<BuildingsInitSystem>().AsSingle();
			Container.Bind<PopulationIncomeDisplay>().AsSingle();
			Container.Bind<FogIncomeDisplay>().AsSingle();
			Container.Bind<HexUnfocusSystem>().AsSingle();
			Container.Bind<StatsInitializeSystem>().AsSingle();
			Container.Bind<ApplyHeroStats>().AsSingle();
			Container.Bind<LevelInitializeSystem>().AsSingle();
			Container.Bind<LevelUpButtonText>().AsSingle();
			Container.Bind<AOToLvlUpInitializeSystem>().AsSingle();
			Container.Bind<AOIncomeFromSubjectsSystem>().AsSingle();
			Container.Bind<GetSubjectsToAoInitializeSystem>().AsSingle();
			Container.Bind<InitializeAOComponents>().AsSingle();
		}
	}
}