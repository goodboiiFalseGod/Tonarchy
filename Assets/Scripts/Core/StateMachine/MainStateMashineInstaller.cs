using System.Linq;
using Tonarchy.MiniGame.Core.StateMachine.States;
using Zenject;

namespace Tonarchy.MiniGame.Core.StateMachine
{
	public class MainStateMachineInstaller : Installer<MainStateMachineInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<StateRequester>().AsSingle();
			Container.BindInterfacesTo<MainStateMachine>().AsSingle();
			Container.BindInterfacesTo<InitialState>().AsSingle();
			Container.BindInterfacesTo<LoadingState>().AsSingle();
			Container.BindInterfacesTo<MainState>().AsSingle();
			Container.BindInterfacesTo<HexagonDataState>().AsSingle();
			Container.BindInterfacesTo<ClaimNewPackState>().AsSingle();
		}
	}
}