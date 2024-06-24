using System;

namespace Tonarchy.MiniGame.Api.Telegram.Infrastructure
{
	public interface IMiniAppApi
	{
		string InitData { get; }
		IMiniAppButton SettingsButton { get; }
		void SetHeaderColor(string color);
		void Expand();
		void Ready();
		void Close();
		void OnEvent(string eventType, Action eventHandler);
		void OffEvent(string eventType, Action eventHandler);
		void EnableClosingConfirmation();
		void DisableClosingConfirmation();
	}
}