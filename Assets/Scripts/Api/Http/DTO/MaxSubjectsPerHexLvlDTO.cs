using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class MaxSubjectsPerHexLvlDTO
    {
        [JsonProperty(PropertyName = "lvl")]
        public int Level { get; set; }

        [JsonProperty(PropertyName = "maxSubjects")]
        public int MaxSubjects { get; set; }

        [JsonProperty(PropertyName = "fromZeroSec")]
        public int? FromZeroSec { get; set; }

        [JsonProperty(PropertyName = "fromZeroMin")]
        public int FromZeroMin { get; set; }

        [JsonProperty(PropertyName = "fromLastLvlSec")]
        public int FromLastLvlSec { get; set; }
        
        [JsonProperty(PropertyName = "fromLastLvlMin")]
        public int FromLastLvlMin { get; set; }
        
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }
    }
}
