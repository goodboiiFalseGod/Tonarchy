using System;

namespace Tonarchy.MiniGame.Api.Telegram.Infrastructure
{
	public interface IMiniAppButton
	{
		event EventHandler OnClick;
		bool IsVisible { get; }
		void Show();
		void Hide();
	}
}