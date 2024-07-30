using Tonarchy.MiniGame.Api.Telegram;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
	public class InitialState : IInitialState
	{
		private readonly IMiniAppApi _miniAppApi;
		private readonly StateRequester _stateRequester;

		public InitialState(
			StateRequester stateRequester,
			IMiniAppApi miniAppApi
			)
		{
			_miniAppApi = miniAppApi;
			_stateRequester = stateRequester;
		}
		
		public void OnStateEntered()
		{
			_miniAppApi.Ready();
			_miniAppApi.Expand();
			Debug.Log("--- InitialState - OnStateEntered ---");
			_stateRequester.GoToState(StateTrigger.Main);
		}

		public void OnStateExit()
		{
		}
	}
}