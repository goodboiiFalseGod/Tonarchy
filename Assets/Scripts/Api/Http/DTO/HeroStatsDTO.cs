using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class HeroStatsDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "defence")]
        public float Defence { get; set; }

        [JsonProperty(PropertyName = "enlightenment")]
        public int Enlightenment { get; set; }

        [JsonProperty(PropertyName = "defence2")]
        public float Defence2 { get; set; }

        [JsonProperty(PropertyName = "enlightenment2")]
        public int Enlightenment2 { get; set; }

        [JsonProperty(PropertyName = "vivacity")]
        public int Vivacity { get; set; }
    }
}
