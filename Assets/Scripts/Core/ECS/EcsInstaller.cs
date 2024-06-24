using Zenject;

namespace Tonarchy.MiniGame.Core.ECS
{
	public class EcsInstaller : Installer<EcsInstaller>
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesTo<EcsStartup>().AsSingle();
		}
	}
}