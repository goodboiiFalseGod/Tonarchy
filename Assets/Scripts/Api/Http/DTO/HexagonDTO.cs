using Newtonsoft.Json;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
	public class HexagonDTO
	{
		[JsonProperty(PropertyName = "id")]
		public string Id { get; set; }
		[JsonProperty(PropertyName = "userId")]
		public string UserId { get; set; }
		[JsonProperty(PropertyName = "coordinates")]
		public byte[] Coordinates { get; set; }
		[JsonProperty(PropertyName = "type")]
		public BiomeType Type { get; set; }
		[JsonProperty(PropertyName = "population")]
		public byte Population;
		[JsonProperty(PropertyName = "mistRate")]
		public byte MistRate;
		[JsonProperty(PropertyName = "chip")]
		public string Chip;
	}
}