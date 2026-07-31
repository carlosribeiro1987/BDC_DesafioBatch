using BigDataCorp.DesafioBatch.Rules;
using BigDataCorp.DesafioBatch.Tests.TestData;
using FluentAssertions;

namespace BigDataCorp.DesafioBatch.Tests.Rules {
    public class ClubExportFilterTests {
        ClubExportFilter _filter = new ClubExportFilter();

        [Fact]
        public void ShouldExport_ShouldReturnTrue_WhenClubIsInSerieA() {
            // Arrange
            var corinthians = JsonHelper.FromJson(ClubJson.Corinthians);

            // Act
            var result = _filter.ShouldExport(corinthians);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void ShouldExport_ShouldReturnTrue_WhenClubIsInSerieB() {
            // Arrange
            var santos = JsonHelper.FromJson(ClubJson.Santos);

            // Act
            var result = _filter.ShouldExport(santos);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void ShouldExport_ShouldReturnFalse_WhenClubIsNotInSerieAOrSerieB() {
            // Arrange
            var nacional = JsonHelper.FromJson(ClubJson.Nacional);
            // Act
            var result = _filter.ShouldExport(nacional);

            // Assert
            result.Should().BeFalse();

        }
    }
}
