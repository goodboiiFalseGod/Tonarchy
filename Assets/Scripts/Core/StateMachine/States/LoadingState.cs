using System;
using Tonarchy.MiniGame.Api.Telegram;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using Tonarchy.MiniGame.UI;
using UnityEngine;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
	public class LoadingState : ILoadingState
	{
		private const string FirstEnterStoreName = "IsFirstEnter";
		private const string HeaderColor = "#21212A";
		private readonly IMiniAppApi _miniAppApi;
		private readonly StateRequester _stateRequester;
		private readonly TutorialWindow _tutorialPanel;
		private readonly HeroesWindow _heroesWindow;
		private readonly IncomeWindow _incomeWindow;

		public LoadingState(
			StateRequester stateRequester,
			TutorialWindow tutorialPanel,
			HeroesWindow heroesWindow,
			IncomeWindow incomeWindow
			)
		{
			_miniAppApi = MiniAppApiProvider.Create();
			_stateRequester = stateRequester;
			_tutorialPanel = tutorialPanel;
			_heroesWindow = heroesWindow;
			_incomeWindow = incomeWindow;
		}
		
		public void OnStateEntered()
		{
			_heroesWindow.gameObject.SetActive(false);
			_incomeWindow.gameObject.SetActive(false);
			
			_miniAppApi.Ready();
			_miniAppApi.Expand();
			_miniAppApi.SetHeaderColor(HeaderColor);

			// var isFirstEnter = Convert.ToBoolean(PlayerPrefs.GetInt(FirstEnterStoreName, 1));
			// if (isFirstEnter)
			// {
				_tutorialPanel.Toggle(true);
				_tutorialPanel.CloseButton.onClick.AddListener(HandleCloseButtonClick);
				// PlayerPrefs.SetInt(FirstEnterStoreName, 0);
			// }
			// else
			// {
			// 	_stateRequester.GoToState(StateTrigger.Main);
			// }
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