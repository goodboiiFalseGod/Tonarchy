using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class TabsToOpenDTO
    {
        [JsonProperty(PropertyName = "hex")] public int Hex { get; set; }

        [JsonProperty(PropertyName = "tapsAmount")]
        public int TapsAmount { get; set; }

        [JsonProperty(PropertyName = "sec")] public int Sec { get; set; }
    }
}
