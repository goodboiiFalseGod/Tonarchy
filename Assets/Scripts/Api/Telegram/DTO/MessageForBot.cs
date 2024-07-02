using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Telegram.DTO
{
	public class MessageForBot
	{
		[JsonProperty(PropertyName = "method")]
		public string Method { get; set; }
		[JsonProperty(PropertyName = "params")]
		public string[] Params { get; set; }
	}
}