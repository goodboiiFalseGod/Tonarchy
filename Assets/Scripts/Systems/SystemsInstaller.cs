using Zenject;

namespace Tonarchy.MiniGame.Systems
{
	public class SystemsInstaller : Installer<SystemsInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<MapInitializationSystem>().AsSingle();
		}
	}
}