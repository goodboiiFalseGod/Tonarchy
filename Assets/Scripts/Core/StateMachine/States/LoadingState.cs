using Tonarchy.MiniGame.Api.Telegram;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
	public class LoadingState : ILoadingState
	{
		private readonly IMiniAppApi _miniAppApi;
		private readonly StateRequester _stateRequester;

		public LoadingState(StateRequester stateRequester)
		{
			_miniAppApi = MiniAppApiProvider.Create();
			_stateRequester = stateRequester;
		}
		
		public void OnStateEntered()
		{
			_miniAppApi.Ready();
			_miniAppApi.Expand();
			_stateRequester.GoToState(StateTrigger.Main);
		}

		public void OnStateExit()
		{
		}
	}
}