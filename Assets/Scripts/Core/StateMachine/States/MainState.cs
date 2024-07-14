using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Core.ECS;
using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using Zenject;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
    public class MainState : IMainState
	{
		private readonly UserRequests _userRequests;
		private readonly ServicesInitializer _servicesInitializer;
		private readonly DiContainer _diContainer;

		//mock
		private bool _firstLaunch = true;

		public MainState(DiContainer diContainer, UserRequests userRequests, ServicesInitializer servicesInitializer)
		{
			_diContainer = diContainer;
			_servicesInitializer = servicesInitializer;
			_userRequests = userRequests;
		}

        public async void OnStateEntered()
		{
			if (_firstLaunch)
			{
				DiContainer subContainer = _diContainer.CreateSubContainer();
			
				await _userRequests.GetUserInfo();
				await _servicesInitializer.InitializeServices(subContainer);

				EcsInstaller.Install(subContainer);
				subContainer.Resolve<EcsStartup>();

				_firstLaunch = false;
			}
		}

		public void OnStateExit()
		{
			
		}
	}
}