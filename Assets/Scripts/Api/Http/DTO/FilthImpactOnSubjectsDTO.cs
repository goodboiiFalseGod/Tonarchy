using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class FilthImpactOnSubjectsDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "filth")]
        public float Filth { get; set; }

        [JsonProperty(PropertyName = "subjects")]
        public float Subjects { get; set; }
    }
}
