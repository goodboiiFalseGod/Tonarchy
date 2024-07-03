using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class AoIncomeCoefficientDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "lvl")]
        public int Lvl { get; set; }

        [JsonProperty(PropertyName = "coeff")]
        public float Coeff { get; set; }
    }
}
