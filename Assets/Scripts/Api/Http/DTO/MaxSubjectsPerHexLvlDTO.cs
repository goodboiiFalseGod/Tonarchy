using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class MaxSubjectsPerHexLvlDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "hexLevel")]
        public int HexLevel { get; set; }

        [JsonProperty(PropertyName = "heroLvl")]
        public int? HeroLvl { get; set; }

        [JsonProperty(PropertyName = "maxAo")]
        public int MaxAo { get; set; }

        [JsonProperty(PropertyName = "timeToMax")]
        public int TimeToMax { get; set; }
    }
}
