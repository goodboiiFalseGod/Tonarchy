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
		}
	}
}