using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class SubjectsToAoDTO
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "subjectLimit")]
        public int? SubjectLimit { get; set; }

        [JsonProperty(PropertyName = "hexLevel")]
        public int? HexLevel { get; set; }

        [JsonProperty(PropertyName = "heroLevel")]
        public int? HeroLevel { get; set; }

        [JsonProperty(PropertyName = "subjects")]
        public int Subjects { get; set; }

        [JsonProperty(PropertyName = "aoPerSec")]
        public float AoPerSec { get; set; }
    }
}
