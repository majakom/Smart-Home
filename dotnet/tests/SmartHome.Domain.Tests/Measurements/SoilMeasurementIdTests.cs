using SmartHome.Domain.Measurements;

namespace SmartHome.Domain.Tests.Measurements;

public class SoilMeasurementIdTests
{
    [Fact]
    public void Constructor_PreservesProvidedValue()
    {
        // Arrange
        Guid value = Guid.NewGuid();

        // Act
        SoilMeasurementId measurementId = new(value);

        // Assert
        Assert.Equal(value, measurementId.Value);
    }

    [Fact]
    public void New_ReturnsNonEmptyId()
    {
        // Act
        SoilMeasurementId measurementId = SoilMeasurementId.New();

        // Assert
        Assert.False(measurementId.IsEmpty);
    }

    [Fact]
    public void IsEmpty_ReturnsTrue_WhenValueIsEmpty()
    {
        // Arrange
        SoilMeasurementId measurementId = new(Guid.Empty);

        // Act & Assert
        Assert.True(measurementId.IsEmpty);
    }

    [Fact]
    public void IsEmpty_ReturnsFalse_WhenValueIsNotEmpty()
    {
        // Arrange
        SoilMeasurementId measurementId = new(Guid.NewGuid());

        // Act & Assert
        Assert.False(measurementId.IsEmpty);
    }

    [Fact]
    public void Default_ReturnsEmptyId()
    {
        // Act
        SoilMeasurementId measurementId = default;

        // Assert
        Assert.True(measurementId.IsEmpty);
    }

    [Fact]
    public void Equals_ReturnsTrue_WhenValuesMatch()
    {
        // Arrange
        Guid value = Guid.NewGuid();

        // Act & Assert
        Assert.Equal(new SoilMeasurementId(value), new SoilMeasurementId(value));
    }
}
