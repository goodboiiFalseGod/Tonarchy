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
		public int[] Coordinates { get; set; }
		[JsonProperty(PropertyName = "type")]
		public BiomeType Type { get; set; }
		[JsonProperty(PropertyName = "population")]
		public int Population { get; set; }
		[JsonProperty(PropertyName = "mistRate")]
		public byte MistRate { get; set; }
		[JsonProperty(PropertyName = "level")]
		public byte Level { get; set; }
		[JsonProperty(PropertyName = "income")]
		public int Income { get; set; }
		[JsonProperty(PropertyName = "chipId")]
		public string Chip { get; set; }
		[JsonProperty(PropertyName = "clicks")]
		public string Clicks { get; set; }
		[JsonProperty(PropertyName = "remainingClicks")]
		public string RemainingClicks { get; set; }
	}
}