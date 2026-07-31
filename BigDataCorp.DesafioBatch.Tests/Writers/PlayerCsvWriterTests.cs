using BigDataCorp.DesafioBatch.Tests.TestData;
using BigDataCorp.DesafioBatch.Writers;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BigDataCorp.DesafioBatch.Tests.Writers {
    public class PlayerCsvWriterTests {
        [Fact]
        public void Write_ShouldWriteAllPlayers() {
            // Arrange
            var club = JsonHelper.FromJson(ClubJson.Corinthians);

            var path = Path.GetTempFileName();

            try {
                using(var writer = new PlayerCsvWriter(path)) {
                    // Act
                    writer.Write(club);
                }

                // Assert
                var lines = File.ReadAllLines(path);

                lines.Should().HaveCount(club.Players.Count + 1);
                lines[0].Should().Be(ExpectedPlayerCsv.CsvHeader);
                lines[1].Should().Be(ExpectedPlayerCsv.FirstCorinthiansPlayerCsv);
                lines[2].Should().Be(ExpectedPlayerCsv.SecondCorinthiansPlayerCsv);
                lines[3].Should().Be(ExpectedPlayerCsv.ThirdCorinthiansPlayerCsv);
            }
            finally {
                File.Delete(path);
            }
        }

        [Fact]
        public void Write_ShouldWriteOnlyHeader_WhenClubHasNoPlayers() {
            // Arrange
            var club = JsonHelper.FromJson(ClubJson.Nacional);
            var path = Path.GetTempFileName();

            try {
                using(var writer = new PlayerCsvWriter(path)) {
                    // Act
                    writer.Write(club);
                }

                // Assert
                var lines = File.ReadAllLines(path);

                lines.Should().HaveCount(1);
                lines[0].Should().Be(ExpectedPlayerCsv.CsvHeader);
            }
            finally {
                File.Delete(path);
            }
        }
    }
}
