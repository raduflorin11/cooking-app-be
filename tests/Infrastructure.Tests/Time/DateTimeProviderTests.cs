using Infrastructure.Time;
using Xunit;

namespace Infrastructure.Tests.Time;

public class DateTimeProviderTests
{
    [Fact]
    public void UtcNow_ReturnsCurrentUtcTime()
    {
        // Arrange
        var dateTimeProvider = new DateTimeProvider();
        var beforeCall = DateTime.UtcNow;

        // Act
        DateTime result = dateTimeProvider.UtcNow;

        var afterCall = DateTime.UtcNow;

        // Assert
        Assert.True(result >= beforeCall);
        Assert.True(result <= afterCall);
    }

    [Fact]
    public void UtcNow_ReturnsUtcKindDateTime()
    {
        // Arrange
        var dateTimeProvider = new DateTimeProvider();

        // Act
        DateTime result = dateTimeProvider.UtcNow;

        // Assert
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void UtcNow_CanBeCalledMultipleTimes()
    {
        // Arrange
        var dateTimeProvider = new DateTimeProvider();

        // Act
        DateTime result1 = dateTimeProvider.UtcNow;
        DateTime result2 = dateTimeProvider.UtcNow;

        // Assert
        Assert.True(result2 >= result1);
    }

    [Fact]
    public void UtcNow_ReturnsNonZeroDateTime()
    {
        // Arrange
        var dateTimeProvider = new DateTimeProvider();

        // Act
        DateTime result = dateTimeProvider.UtcNow;

        // Assert
        Assert.NotEqual(DateTime.MinValue, result);
        Assert.NotEqual(DateTime.MaxValue, result);
    }
}
