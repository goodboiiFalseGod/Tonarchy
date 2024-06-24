namespace Tonarchy.MiniGame.Api.Http.Utils
{
	public static class UrlBuilder
	{
		private const string Domain = "http://localhost:3100";
		private const string ApiVersion = "api";

		public static string GetURL()
		{
			return $"{Domain}/{ApiVersion}/";
		}
	}
}