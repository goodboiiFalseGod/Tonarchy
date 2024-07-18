namespace Tonarchy.MiniGame.Api.Http.Utils
{
	public static class UrlBuilder
	{
		private const string ApiVersion = "api";
		
#if UNITY_EDITOR
		private const string Domain = "https://test.tonarchy.tech";
#elif UNITY_WEBGL
		private const string Domain = "";
#endif

		public static string GetURL()
		{
			return $"{Domain}/{ApiVersion}/";
		}
	}
}