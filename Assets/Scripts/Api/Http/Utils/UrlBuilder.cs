namespace Tonarchy.MiniGame.Api.Http.Utils
{
	public static class UrlBuilder
	{
		private const string Domain = "https://test.tonarchy.tech";
		private const string ApiVersion = "api";

		public static string GetURL()
		{
			return $"{Domain}/{ApiVersion}/";
		}
	}
}