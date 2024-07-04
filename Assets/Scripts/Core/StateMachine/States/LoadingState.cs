using Tonarchy.MiniGame.Api.Telegram;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
	public class LoadingState : ILoadingState
	{
		private readonly IMiniAppApi _miniAppApi;
		private readonly StateRequester _stateRequester;
		private readonly TutorialWindow _tutorialPanel;

		public LoadingState(StateRequester stateRequester, TutorialWindow tutorialPanel)
		{
			_miniAppApi = MiniAppApiProvider.Create();
			_stateRequester = stateRequester;
			_tutorialPanel = tutorialPanel;
		}
		
		public void OnStateEntered()
		{
			_miniAppApi.Ready();
			_miniAppApi.Expand();
			_tutorialPanel.Toggle(true);
			_tutorialPanel.CloseButton.onClick.AddListener(HandleCloseButtonClick);
		}

		public void OnStateExit()
		{
		}

		private void HandleCloseButtonClick()
		{
			_tutorialPanel.Toggle(false);
			_stateRequester.GoToState(StateTrigger.Main);
			_tutorialPanel.CloseButton.onClick.RemoveListener(HandleCloseButtonClick);
		}
	}
}