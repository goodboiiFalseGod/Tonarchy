using System.Runtime.InteropServices;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public class WebGLInterlayer
	{
		[DllImport("__Internal")]
		public static extern string ApiIsAvailable();
		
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
		public static extern string GetResponses();
	}
}