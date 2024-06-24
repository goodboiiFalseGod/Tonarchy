using System;

namespace Tonarchy.MiniGame.Api.Telegram.Infrastructure
{
	public interface IMiniAppButton
	{
		bool IsVisible { get; }
		void OnClick(Action callback);
		void OffClick(Action callback);
		void Show();
		void Hide();
	}
}