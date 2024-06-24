using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using Zenject;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public class TelegramApiInstaller : Installer<TelegramApiInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<IMiniAppApi>().FromMethod(MiniAppApiProvider.Create);
		}
	}
}