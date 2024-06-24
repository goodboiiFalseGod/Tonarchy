using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Telegram;
using Tonarchy.MiniGame.Core.ECS;
using Tonarchy.MiniGame.Core.StateMachine;
using Tonarchy.MiniGame.Services;
using Tonarchy.MiniGame.Systems;
using Zenject;

namespace Tonarchy.MiniGame
{
	public class GameInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			MainStateMachineInstaller.Install(Container);
			TelegramApiInstaller.Install(Container);
			HttpApiInstaller.Install(Container);
			ServicesInstaller.Install(Container);
			SystemsInstaller.Install(Container);
			EcsInstaller.Install(Container);
		}
	}
}