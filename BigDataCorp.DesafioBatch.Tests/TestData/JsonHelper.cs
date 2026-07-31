using BigDataCorp.DesafioBatch.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BigDataCorp.DesafioBatch.Tests.TestData {
    public static class JsonHelper {
        public static string CreateFile(params string[] lines) {
            var path = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.jsonl");

            File.WriteAllLines(path, lines);

            return path;
        }

        public static void DeleteFile(string path) {
            if(File.Exists(path))
                File.Delete(path);
        }

        public static Club FromJson(string json) {
            return JsonSerializer.Deserialize<Club>(json)
                ?? throw new InvalidOperationException("JSON inválido.");
        }
    }
}
