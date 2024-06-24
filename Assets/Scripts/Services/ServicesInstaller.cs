using Tonarchy.MiniGame.Services.Implementation;
using Zenject;

namespace Tonarchy.MiniGame.Services
{
	public class ServicesInstaller : Installer<ServicesInstaller>
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesTo<MapService>().AsSingle();
		}
	}
}