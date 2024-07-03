using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class SubjectsIncomeDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "condition")]
        public int Condition { get; set; }

        [JsonProperty(PropertyName = "subjects")]
        public float Subjects { get; set; }

        [JsonProperty(PropertyName = "perSeconds")]
        public int PerSeconds { get; set; }
    }
}
