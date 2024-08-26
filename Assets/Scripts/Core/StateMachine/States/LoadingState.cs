using System;
using Cysharp.Threading.Tasks;
using IngameDebugConsole;
using Tonarchy.MiniGame.Api.Http;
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
		private readonly DebugLogManager _debugLogManager;
		private readonly GameSaveRequests _gameSaveRequests;

		public static string saveResult;
		
		public LoadingState(
			StateRequester stateRequester,
			TutorialWindow tutorialPanel,
			HeroesWindow heroesWindow,
			IncomeWindow incomeWindow,
			IMiniAppApi miniAppApi,
			DebugLogManager debugLogManager, 
			GameSaveRequests gameSaveRequests)
		{
			_miniAppApi = miniAppApi;
			_stateRequester = stateRequester;
			_tutorialPanel = tutorialPanel;
			_heroesWindow = heroesWindow;
			_incomeWindow = incomeWindow;
			_debugLogManager = debugLogManager;
			_gameSaveRequests = gameSaveRequests;
		}
		
		public async void OnStateEntered()
		{
			_heroesWindow.gameObject.SetActive(false);
			_incomeWindow.gameObject.SetActive(false);
			
			_miniAppApi.Ready();
			_miniAppApi.Expand();
			_miniAppApi.SetHeaderColor(HeaderColor);
			_miniAppApi.SettingsButton.Show();
			_miniAppApi.SettingsButton.OnClick += OpenConsole;

			saveResult = await _gameSaveRequests.TryGetGameSave();
			
			_stateRequester.GoToState(StateTrigger.Main);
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

		private void OpenConsole(object sender, EventArgs eventArgs)
		{
			Debug.Log("OpenConsole");
			_debugLogManager.ShowLogWindow();
		}
	}
}