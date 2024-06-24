using System.Runtime.InteropServices;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public class WebGLInterlayer
	{
		[DllImport("__Internal")]
		public static extern string GetInitData();
	}
}