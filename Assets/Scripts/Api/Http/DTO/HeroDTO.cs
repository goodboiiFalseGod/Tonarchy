using System;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Http.Constants;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
	[Serializable]
	public class HeroDTO
	{
		[JsonProperty(PropertyName = "owner")]
		public string Owner { get; set; }
		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }
		[JsonProperty(PropertyName = "resources")]
		public ResourcesDTO Resources { get; set; }
		[JsonProperty(PropertyName = "currentScript")]
		public string CurrentScript { get; set; }
		[JsonProperty(PropertyName = "scriptsLeft")]
		public int ScriptsLeft { get; set; }
		[JsonProperty(PropertyName = "cooldownUntil")]
		public string CooldownUntil { get; set; }
		[JsonProperty(PropertyName = "vault")]
		public int Vault { get; set; }
		[JsonProperty(PropertyName = "state")]
		public HeroState State { get; set; }

		public HeroDTO() { }
	}
}