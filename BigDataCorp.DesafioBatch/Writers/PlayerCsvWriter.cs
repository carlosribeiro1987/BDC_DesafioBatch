using BigDataCorp.DesafioBatch.Formatting;
using BigDataCorp.DesafioBatch.Models;
using CsvHelper;
using System.Globalization;

namespace BigDataCorp.DesafioBatch.Writers {
    public sealed class PlayerCsvWriter : IDisposable {

        private readonly StreamWriter _streamWriter;
        
        private readonly CsvWriter _csvWriter;
        
        public PlayerCsvWriter(string outputPath) {
            var dirName = Path.GetDirectoryName(outputPath);
            if(!string.IsNullOrWhiteSpace(dirName)) {
                Directory.CreateDirectory(dirName);
            }
            
            _streamWriter = new StreamWriter(outputPath);
            _csvWriter = new CsvWriter(_streamWriter, CultureInfo.InvariantCulture);

            WriteHeader();
        }

        private void WriteHeader() {
            _csvWriter.WriteField("Id do Clube");
            _csvWriter.WriteField("Id do Jogador");
            _csvWriter.WriteField("Nome");
            _csvWriter.WriteField("Idade");
            _csvWriter.WriteField("Gols");
            _csvWriter.WriteField("Data de Estreia");
            _csvWriter.WriteField("Posição");
            _csvWriter.WriteField("Número da Camisa");
            _csvWriter.NextRecord();
        }

        public void Write(Club club) { 
            foreach(var player in club.Players) {
                _csvWriter.WriteField(club.ClubId);
                _csvWriter.WriteField(player.PlayerId);
                _csvWriter.WriteField(player.Name);
                _csvWriter.WriteField(player.Age);
                _csvWriter.WriteField(player.Goals);
                _csvWriter.WriteField(DateFormatter.Format(player.DebutDate));
                _csvWriter.WriteField(player.Position);
                _csvWriter.WriteField(player.ShirtNumber);
                //_csvWriter.WriteField(player.Nationality);
                //_csvWriter.WriteField(player.MarketValue);
                _csvWriter.NextRecord();
            }
        }

        public void Flush() {
            _csvWriter.Flush();
        }

        public void Dispose() {
            _csvWriter.Dispose();
        }
    }
}
