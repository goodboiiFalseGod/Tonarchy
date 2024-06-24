using Zenject;

namespace Tonarchy.MiniGame.Api.Http
{
	public class HttpApiInstaller : Installer<HttpApiInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<HeroesRequests>().AsSingle();
		}
	}
}