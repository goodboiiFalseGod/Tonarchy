using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
	[Serializable]
	public class UserDTO
	{
		[JsonProperty(PropertyName = "id")]
		public string Id { get; set; }
		[JsonProperty(PropertyName = "account")]
		public string Account { get; set; }
		[JsonProperty(PropertyName = "hash")]
		public string Hash { get; set; }
		[JsonProperty(PropertyName = "isSetaped")]
		public bool IsSetaped { get; set; }
		[JsonProperty(PropertyName = "wallet")]
		public long Wallet { get; set; }
	}
}