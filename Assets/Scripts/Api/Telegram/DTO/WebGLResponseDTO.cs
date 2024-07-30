using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Telegram.DTO
{
	public class WebGLResponseDTO
	{
		[JsonProperty(PropertyName = "messages")]
		public WebGLMessageDTO[] Messages { get; set; }
		[JsonProperty(PropertyName = "events")]
		public WebGLEventDTO[] Events { get; set; }
	}
}