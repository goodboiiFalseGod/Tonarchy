using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class TapsToRemoveFilthDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "tapsAmount")]
        public int TapsAmount { get; set; }

        [JsonProperty(PropertyName = "filth")]
        public int Filth { get; set; }

        [JsonProperty(PropertyName = "sec")]
        public int Sec { get; set; }
    }
}
