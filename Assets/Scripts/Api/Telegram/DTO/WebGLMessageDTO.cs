using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Telegram.Constants;

namespace Tonarchy.MiniGame.Api.Telegram.DTO
{
	public class WebGLMessageDTO
	{
		[JsonProperty(PropertyName = "id")]
		public string Id { get; set; }

		[JsonProperty(PropertyName = "status")]
		public WebGLMessageStatus Status;

		[JsonProperty(PropertyName = "payload")]
		public string Payload;
	}
}