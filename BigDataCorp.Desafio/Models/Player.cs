using System.Text.Json.Serialization;

namespace BigDataCorp.DesafioBatch.Models {
    public sealed class Player {
        [JsonPropertyName("player_id")]
        public string PlayerId { get; init; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("age")]
        public int Age { get; init; }

        [JsonPropertyName("goals")]
        public int Goals { get; init; }

        [JsonPropertyName("debut_date")]
        public string? DebutDate { get; init; }

        [JsonPropertyName("position")]
        public string Position { get; init; } = string.Empty;

        [JsonPropertyName("shirt_number")]
        public int ShirtNumber { get; init; }

        [JsonPropertyName("nationality")]
        public string Nationality { get; init; } = string.Empty;

        [JsonPropertyName("market_value")]
        public decimal MarketValue { get; init; }
    }
}
