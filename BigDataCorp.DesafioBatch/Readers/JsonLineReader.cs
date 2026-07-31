using BigDataCorp.DesafioBatch.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BigDataCorp.DesafioBatch.Readers {
    public sealed class JsonLineReader {
        private readonly JsonSerializerOptions _jsonOptions = new() { 
            PropertyNameCaseInsensitive = true 
        };

        public IEnumerable<Club> Read(string path) {
            if(!File.Exists(path))
                throw new FileNotFoundException("Input file not found.", path);
            using(var reader = new StreamReader(path)) {
                string? line;
                while((line = reader.ReadLine()) is not null) {
                    if(string.IsNullOrWhiteSpace(line)) {
                        continue;
                    }
                    Club? club;
                    try {
                        club = JsonSerializer.Deserialize<Club>(line, _jsonOptions);
                    }
                    catch(JsonException ex) {
                        Console.WriteLine($"JSON Error: {ex.Message}.");
                        continue;
                    }
                    if(club is not null) {
                        yield return club;
                    }
                }
            }
        }
    }
}
