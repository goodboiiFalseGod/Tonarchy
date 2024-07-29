using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Telegram.Constants;

namespace Tonarchy.MiniGame.Api.Telegram.DTO
{
	internal class WebGLMessageDTO
	{
		[JsonProperty] internal string id;

		[JsonProperty] internal WebGLMessageStatus status;

		[JsonProperty] internal string payload;
	}
}