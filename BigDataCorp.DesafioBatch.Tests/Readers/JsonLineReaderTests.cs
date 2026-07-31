using BigDataCorp.DesafioBatch.Readers;
using BigDataCorp.DesafioBatch.Tests.TestData;
using FluentAssertions;

namespace BigDataCorp.DesafioBatch.Tests.Readers {
    public class JsonLineReaderTests {
        private readonly JsonLineReader _reader = new();

        [Fact]
        public void Read_ShouldReturnClub_WhenJsonIsValid() {
            // Arrange
            var path = JsonHelper.CreateFile(ClubJson.Corinthians);

            try {                

                // Act
                var clubs = _reader.Read(path).ToList();

                // Assert
                clubs.Should().HaveCount(1);

                clubs[0].ClubId.Should().Be("SCCP");
                clubs[0].Name.Should().Be("Sport Club Corinthians Paulista");
            }
            finally {
                JsonHelper.DeleteFile(path);
            }
        }

        [Fact]
        public void Read_ShouldReturnAllClubs_WhenAllLinesAreValid() {
            // Arrange
            var path = JsonHelper.CreateFile(
                ClubJson.Corinthians,
                ClubJson.Santos);

            try {

                // Act
                var clubs = _reader.Read(path).ToList();

                // Assert
                clubs.Should().HaveCount(2);

                clubs.Select(c => c.ClubId)
                    .Should()
                    .BeEquivalentTo("SCCP", "SFC");
            }
            finally {
                JsonHelper.DeleteFile(path);
            }
        }

        [Fact]
        public void Read_ShouldSkipInvalidJson_WhenFileContainsInvalidLines() {
            // Arrange
            var path = JsonHelper.CreateFile(
                ClubJson.Invalid_1,
                ClubJson.Corinthians,
                ClubJson.Invalid_2,
                ClubJson.Santos,
                ClubJson.Invalid_3);

            try {
                // Act
                var clubs = _reader.Read(path).ToList();

                // Assert
                clubs.Should().HaveCount(2);

                clubs.Select(c => c.ClubId)
                    .Should()
                    .BeEquivalentTo("SCCP", "SFC");
            }
            finally {
                JsonHelper.DeleteFile(path);
            }
        }

        [Fact]
        public void Read_ShouldReturnEmptyCollection_WhenFileIsEmpty() {
            // Arrange
            var path = JsonHelper.CreateFile();

            try {

                // Act
                var clubs = _reader.Read(path).ToList();

                // Assert
                clubs.Should().BeEmpty();
            }
            finally {
                JsonHelper.DeleteFile(path);
            }
        }

        [Fact]
        public void Read_ShouldThrowFileNotFoundException_WhenFileDoesNotExist() {
            // Act
            var action = () => _reader.Read("arquivo-inexistente.jsonl").ToList();

            // Assert
            action.Should().Throw<FileNotFoundException>();
        }
    }
}
