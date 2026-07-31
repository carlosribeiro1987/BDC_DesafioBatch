using BigDataCorp.DesafioBatch.Tests.TestData;
using BigDataCorp.DesafioBatch.Writers;
using CsvHelper;
using FluentAssertions;
using System.Globalization;

namespace BigDataCorp.DesafioBatch.Tests.Writers {
    public class ClubCsvWriterTests {




        [Fact]
        public void Write_ShouldCreateCsvWithHeaderAndClub() {
            // Arrange
            var club = JsonHelper.FromJson(ClubJson.Corinthians);
            var path = Path.GetTempFileName();

            try {
                using(var writer = new ClubCsvWriter(path)) {
                    // Act
                    writer.Write(club);
                }

                // Assert
                var lines = File.ReadAllLines(path);

                lines.Should().HaveCount(2);

                lines[0].Should().Be(ExpectedClubCsv.CsvHeader);

                lines[1].Should().Contain("SCCP");
                lines[1].Should().Contain("Sport Club Corinthians Paulista");
                lines[1].Should().Contain("SERIE A");
            }
            finally {
                File.Delete(path);
            }
        }

        [Fact]
        public void Write_ShouldAppendMultipleClubs_WhenCalledMultipleTimes() {
            // Arrange
            var corinthians = JsonHelper.FromJson(ClubJson.Corinthians);
            var santos = JsonHelper.FromJson(ClubJson.Santos);

            var path = Path.GetTempFileName();

            try {
                using(var writer = new ClubCsvWriter(path)) {
                    // Act
                    writer.Write(corinthians);
                    writer.Write(santos);
                }

                // Assert
                var lines = File.ReadAllLines(path);

                lines.Should().HaveCount(3);

                lines[0].Should().Be(ExpectedClubCsv.CsvHeader);
                lines[1].Should().Be(ExpectedClubCsv.CorinthiansExpectedCsv);
                lines[2].Should().Be(ExpectedClubCsv.SantosExpectedCsv);
            }
            finally {
                File.Delete(path);
            }
        }

        [Fact]
        public void Write_ShouldWriteEmptyNickname_WhenNicknameIsNull() {
            // Arrange
            var santos = JsonHelper.FromJson(ClubJson.Santos);
            var path = Path.GetTempFileName();

            try {
                using(var writer = new ClubCsvWriter(path)) {
                    // Act
                    writer.Write(santos);
                }

                // Assert

                using var reader = new StreamReader(path);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                csv.Read();
                csv.ReadHeader();
                csv.Read();

                csv.HeaderRecord.Should().Contain("Apelido");
                csv.GetField("Nome").Should().Be("Santos Futebol Clube");
                csv.GetField("Apelido").Should().BeEmpty();



            }
            finally {
                File.Delete(path);
            }
        }
    }
}
