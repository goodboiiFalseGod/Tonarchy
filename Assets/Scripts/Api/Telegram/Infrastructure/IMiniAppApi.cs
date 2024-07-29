using System;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Telegram.DTO;

namespace Tonarchy.MiniGame.Api.Telegram.Infrastructure
{
	public interface IMiniAppApi
	{
		IMiniAppButton SettingsButton { get; }

		string GetInitData();
		void SetHeaderColor(string color);
		void Expand();
		void Ready();
		void SendMessageToBot(MessageForBot message);
		void Close();
		void OnEvent(string eventType, Action eventHandler);
		void OffEvent(string eventType, Action eventHandler);
		void EnableClosingConfirmation();
		void DisableClosingConfirmation();
	}
}