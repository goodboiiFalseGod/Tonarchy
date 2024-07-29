using System;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Telegram.Implementation
{
	public class SettingsButtonMock : IMiniAppButton
	{
		public event EventHandler OnClick;

		public bool IsVisible => true;

		public void Show() { }

		public void Hide() { }
	}
}