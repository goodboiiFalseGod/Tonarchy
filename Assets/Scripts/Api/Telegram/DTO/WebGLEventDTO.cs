using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Telegram.Constants;

namespace Tonarchy.MiniGame.Api.Telegram.DTO
{
	public class WebGLEventDTO
	{
		[JsonProperty(PropertyName = "id")]
		public string Id { get; set; }

		[JsonProperty(PropertyName = "payload")]
		public string Payload;
	}
}