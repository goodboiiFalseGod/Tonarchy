using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
	public class ResourcesDTO
	{
		[JsonProperty(PropertyName = "army")]
		public int Army { get; set; }
		[JsonProperty(PropertyName = "provision")]
		public int Provision { get; set; }
		[JsonProperty(PropertyName = "line")]
		public int Line { get; set; }
		[JsonProperty(PropertyName = "tools")]
		public int Tools { get; set; }
		[JsonProperty(PropertyName = "mysteryCurrency")]
		public int MysteryCurrency { get; set; }

		public ResourcesDTO() { }
	}
}