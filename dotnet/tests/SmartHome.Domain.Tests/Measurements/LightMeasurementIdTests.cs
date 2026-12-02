using SmartHome.Domain.Measurements;

namespace SmartHome.Domain.Tests.Measurements;

public class LightMeasurementIdTests
{
    [Fact]
    public void Constructor_PreservesProvidedValue()
    {
        // Arrange
        Guid value = Guid.NewGuid();

        // Act
        LightMeasurementId measurementId = new(value);

        // Assert
        Assert.Equal(value, measurementId.Value);
    }

    [Fact]
    public void New_ReturnsNonEmptyId()
    {
        // Act
        LightMeasurementId measurementId = LightMeasurementId.New();

        // Assert
        Assert.False(measurementId.IsEmpty);
    }

    [Fact]
    public void IsEmpty_ReturnsTrue_WhenValueIsEmpty()
    {
        // Arrange
        LightMeasurementId measurementId = new(Guid.Empty);

        // Act & Assert
        Assert.True(measurementId.IsEmpty);
    }

    [Fact]
    public void IsEmpty_ReturnsFalse_WhenValueIsNotEmpty()
    {
        // Arrange
        LightMeasurementId measurementId = new(Guid.NewGuid());

        // Act & Assert
        Assert.False(measurementId.IsEmpty);
    }

    [Fact]
    public void Default_ReturnsEmptyId()
    {
        // Act
        LightMeasurementId measurementId = default;

        // Assert
        Assert.True(measurementId.IsEmpty);
    }

    [Fact]
    public void Equals_ReturnsTrue_WhenValuesMatch()
    {
        // Arrange
        Guid value = Guid.NewGuid();

        // Act & Assert
        Assert.Equal(new LightMeasurementId(value), new LightMeasurementId(value));
    }
}
