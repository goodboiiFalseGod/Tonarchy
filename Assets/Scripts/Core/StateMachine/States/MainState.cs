using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using Zenject;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
    public class MainState : IMainState
	{
		private UserRequests _userRequests;

		public MainState(UserRequests userRequests, DiContainer diContainer, HeroesRequests heroesRequests)
		{
			_userRequests = userRequests;
		}

        public async void OnStateEntered()
		{
			await _userRequests.GetUserInfo();
        }

		public void OnStateExit()
		{
			
		}
	}
}