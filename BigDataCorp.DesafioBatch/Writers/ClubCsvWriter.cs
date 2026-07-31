using BigDataCorp.DesafioBatch.Formatting;
using BigDataCorp.DesafioBatch.Models;
using CsvHelper;
using System.Globalization;
using System.Text;

namespace BigDataCorp.DesafioBatch.Writers {
    public sealed class ClubCsvWriter : IDisposable {


        private readonly StreamWriter _streamWriter;

        private readonly CsvWriter _csvWriter;

        public ClubCsvWriter(string outputPath) {
            var dirName = Path.GetDirectoryName(outputPath);
            if(!string.IsNullOrWhiteSpace(dirName)) {
                Directory.CreateDirectory(dirName);
            }

            _streamWriter = new StreamWriter(outputPath, false, Encoding.UTF8);
            _csvWriter = new CsvWriter(_streamWriter, CultureInfo.InvariantCulture);

            WriteHeader();
        }

        private void WriteHeader() {
            _csvWriter.WriteField("Id do Clube");
            _csvWriter.WriteField("Nome");
            _csvWriter.WriteField("Campeonato");
            _csvWriter.WriteField("Data de Fundação");
            _csvWriter.WriteField("Cidade");
            _csvWriter.WriteField("Estado");
            _csvWriter.WriteField("País");
            _csvWriter.WriteField("Estádio");
            _csvWriter.WriteField("Presidente");
            _csvWriter.WriteField("Apelido");
            _csvWriter.WriteField("Cores");
            _csvWriter.NextRecord();
        }

        public void Write(Club club) {
            _csvWriter.WriteField(club.ClubId);
            _csvWriter.WriteField(club.Name);
            _csvWriter.WriteField(club.Championship);
            _csvWriter.WriteField(DateFormatter.Format(club.FoundingDate));
            _csvWriter.WriteField(club.City);
            _csvWriter.WriteField(club.State);
            _csvWriter.WriteField(club.Country);
            _csvWriter.WriteField(club.Stadium);
            _csvWriter.WriteField(club.President);
            _csvWriter.WriteField(club.Nickname ?? string.Empty);
            _csvWriter.WriteField(string.Join("|", club.Colors));
            _csvWriter.NextRecord();
        }

        public void Flush() {
            _csvWriter.Flush();
        }

        public void Dispose() {
            _csvWriter.Dispose();
        }
    }
}
