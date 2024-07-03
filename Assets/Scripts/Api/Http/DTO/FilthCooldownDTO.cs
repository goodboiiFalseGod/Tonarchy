using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class FilthCooldownDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "lvl")]
        public int Lvl { get; set; }

        [JsonProperty(PropertyName = "sec")]
        public int Sec { get; set; }
    }
}
