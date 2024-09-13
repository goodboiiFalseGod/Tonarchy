using System;
using Newtonsoft.Json;

namespace Tonarchy.MiniGame.Api.Http.DTO
{
    [Serializable]
    public class User
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "account")]
        public string Account { get; set; }

        [JsonProperty(PropertyName = "hash")]
        public string Hash { get; set; }

        [JsonProperty(PropertyName = "isSetaped")]
        public bool IsSetaped { get; set; }

        [JsonProperty(PropertyName = "wallet")]
        public long Wallet { get; set; }

        [JsonProperty(PropertyName = "fyre")]
        public long Fyre { get; set; }

        [JsonProperty(PropertyName = "questFyre")]
        public long QuestFyre { get; set; }

        [JsonProperty(PropertyName = "level")]
        public int Level { get; set; }

        [JsonProperty(PropertyName = "hexagonCompensation")]
        public int HexagonCompensation { get; set; }
    }

    [Serializable]
    public class UserDTO
    {
        [JsonProperty(PropertyName = "user")]
        public User User { get; set; }

        [JsonProperty(PropertyName = "referralsCount")]
        public int ReferralsCount { get; set; }

        [JsonProperty(PropertyName = "fyreSpeed")]
        public float FyreSpeed { get; set; }
    }
}
