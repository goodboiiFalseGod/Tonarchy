using System.Runtime.InteropServices;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public class WebGLInterlayer
	{
		[DllImport("__Internal")]
		public static extern string ApiIsAvailable();
		
		[DllImport("__Internal")]
		public static extern string ApiIsAvailableAsync(string id);
		
		[DllImport("__Internal")]
		public static extern string GetInitData();
		
		[DllImport("__Internal")]
		public static extern string SetReady();
		
		[DllImport("__Internal")]
		public static extern string ExpandApp();
		
		[DllImport("__Internal")]
		public static extern string CloseApp();
		
		[DllImport("__Internal")]
		public static extern string SetHeaderColor(string color);
		
		[DllImport("__Internal")]
		public static extern string SendMessageToBot(string message);
		
		[DllImport("__Internal")]
		public static extern string SettingsButton_IsVisible();
		
		[DllImport("__Internal")]
		public static extern string SettingsButton_OnEvent();
		
		[DllImport("__Internal")]
		public static extern string SettingsButton_OffEvent();
		
		[DllImport("__Internal")]
		public static extern string SettingsButton_Show();
		
		[DllImport("__Internal")]
		public static extern string SettingsButton_Hide();
		
		[DllImport("__Internal")]
		public static extern string GetResponses();

		// Импортируем метод из JSLib
		[DllImport("__Internal")]
		public static extern void Telegram_HapticFeedback_NotificationOccurred(int type);
	}
}