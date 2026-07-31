using System.Text.Json.Serialization;

namespace BigDataCorp.DesafioBatch.Models {
    public sealed class Club {
        [JsonPropertyName("club_id")] 
        public string ClubId { get; init; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("championship")]
        public string Championship { get; init; } = string.Empty;

        [JsonPropertyName("founding_date")]
        public string? FoundingDate { get; init; }

        [JsonPropertyName("city")]
        public string City { get; init; } = string.Empty;

        [JsonPropertyName("state")]
        public string State { get; init; } = string.Empty;

        [JsonPropertyName("country")]
        public string Country { get; init; } = string.Empty;

        [JsonPropertyName("stadium")]
        public string Stadium { get; init; } = string.Empty;

        [JsonPropertyName("president")]
        public string President{ get; init; } = string.Empty;

        [JsonPropertyName("nickname")]
        public string? Nickname { get; init; }

        [JsonPropertyName("colors")]
        public IReadOnlyList<string> Colors { get; init; } = [];

        [JsonPropertyName("titles")]
        public int Titles { get; init; }

        [JsonPropertyName("players")]
        public IReadOnlyList<Player> Players { get; init; } = [];
    }
}
