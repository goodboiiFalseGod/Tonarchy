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
		[JsonProperty(PropertyName = "protection")]
		public int Protection { get; set; }
		[JsonProperty(PropertyName = "neighbourProtection")]
		public int NeighbourProtection { get; set; }
		[JsonProperty(PropertyName = "enlightenment")]
		public int Enlightenment { get; set; }
		[JsonProperty(PropertyName = "vivacity")]
		public int Vivacity { get; set; }

		public ResourcesDTO() { }
	}
}