using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class AoToLvlUpDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "hexLvl")]
        public int HexLvl { get; set; }

        [JsonProperty(PropertyName = "aoNeeded")]
        public int AoNeeded { get; set; }
    }
}
