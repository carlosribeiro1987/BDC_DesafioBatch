using BigDataCorp.DesafioBatch.Formatting;
using FluentAssertions;

namespace BigDataCorp.DesafioBatch.Tests.Formatting {
    public class DateFormatterTests {

        [Fact]
        public void Format_ShouldReturnFormattedDate_WhenDateIsValid() {
            // Arrange
            const string input = "01/09/1910";

            // Act
            var result = DateFormatter.Format(input);

            // Assert
            result.Should().Be("1910-09-01");
        }
                

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Format_ShouldReturnEmptyString_WhenDateIsNullOrEmpty(string? input) {
            var result = DateFormatter.Format(input);

            result.Should().BeEmpty();
        }

        [Theory]
        [InlineData("data inválida")]
        [InlineData("2025-13-01")]
        [InlineData("2025-02-30")]
        [InlineData("12/34/2025")]
        public void Format_ShouldReturnEmptyString_WhenDateIsInvalid(string input) {

            // Act
            var result = DateFormatter.Format(input);

            // Assert
            result.Should().BeEmpty();
        }

    }
}
