using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class FilthAppearSpeedDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "hexLvl")]
        public string HexLevel { get; set; }

        [JsonProperty(PropertyName = "filth")]
        public float Filth { get; set; }

        [JsonProperty(PropertyName = "secToAdd")]
        public int SecToAdd { get; set; }
    }
}
