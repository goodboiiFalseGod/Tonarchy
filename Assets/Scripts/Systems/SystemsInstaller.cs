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
			Container.Bind<ClearClickedSystem>().AsSingle();
			Container.Bind<HexHealthInitializeSystem>().AsSingle();
			Container.Bind<RaiseHexClearLevelSystem>().AsSingle();
			Container.Bind<UpdateFogTransparency>().AsSingle();
			Container.Bind<HealthAnimHexClickSystem>().AsSingle();
			Container.Bind<CameraCentralizeSystem>().AsSingle();
			Container.Bind<HexSelectionOnClickSystem>().AsSingle();
			Container.Bind<ClearHealthChangedSystem>().AsSingle();
			Container.Bind<FogGrowthSystem>().AsSingle();
			Container.Bind<UpdateCooldownSystem>().AsSingle();
			Container.Bind<SetFogCooldownSystem>().AsSingle();
			Container.Bind<PopInitializeSystem>().AsSingle();
			Container.Bind<PopGrowthSystem>().AsSingle();
			Container.Bind<PopCountDisplaySystem>().AsSingle();
		}
	}
}