using SmartHome.Domain.Sensors;
using SmartHome.TelemetryWorker.Mqtt.Topics.Telemetry;

namespace SmartHome.TelemetryWorker.Tests.Mqtt.Topics.Telemetry;

public sealed class MqttTelemetryCategoriesTests
{
    [Fact]
    public void TryParse_ReturnsTrue_WhenValueIsAirQuality()
    {
        // Arrange
        string value = "air-quality";

        // Act
        bool result = MqttTelemetryCategories.TryParse(
            value,
            out SensorCategory category
        );

        // Assert
        Assert.True(result);
        Assert.Equal(SensorCategory.AirQuality, category);
    }
    
    [Fact]
    public void TryParse_ReturnsTrue_WhenValueIsClimate()
    {
        // Arrange
        string value = "climate";

        // Act
        bool result = MqttTelemetryCategories.TryParse(
            value,
            out SensorCategory category
        );

        // Assert
        Assert.True(result);
        Assert.Equal(SensorCategory.Climate, category);
    }

    [Fact]
    public void TryParse_ReturnsTrue_WhenValueIsLight()
    {
        // Arrange
        string value = "light";

        // Act
        bool result = MqttTelemetryCategories.TryParse(
            value,
            out SensorCategory category
        );

        // Assert
        Assert.True(result);
        Assert.Equal(SensorCategory.Light, category);
    }

    [Fact]
    public void TryParse_ReturnsTrue_WhenValueIsSoil()
    {
        // Arrange
        string value = "soil";

        // Act
        bool result = MqttTelemetryCategories.TryParse(
            value,
            out SensorCategory category
        );

        // Assert
        Assert.True(result);
        Assert.Equal(SensorCategory.Soil, category);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("unknown")]
    [InlineData("")]
    [InlineData("Air-Quality")]
    [InlineData("AIR-QUALITY")]
    [InlineData("AIRQUALITY")]
    [InlineData("airquality")]
    [InlineData("airQuality")]
    [InlineData("AirQuality")]
    [InlineData("Climate")]
    [InlineData("CLIMATE")]
    [InlineData("Light")]
    [InlineData("LIGHT")]
    [InlineData("Soil")]
    [InlineData("SOIL")]
    public void TryParse_ReturnsFalse_WhenCategoryIsUnsupported(string? value)
    {
        // Act
        bool result = MqttTelemetryCategories.TryParse(
            value!,
            out SensorCategory category
        );

        // Assert
        Assert.False(result);
        Assert.Equal(default, category);
    }

    [Fact]
    public void GetName_ReturnsClimate_WhenCategoryIsClimate()
    {
        // Arrange
        SensorCategory category = SensorCategory.Climate;

        // Act
        string result = MqttTelemetryCategories.GetName(category);

        // Assert
        Assert.Equal("climate", result);
    }

    [Fact]
    public void GetName_ReturnsAirQuality_WhenCategoryIsAirQuality()
    {
        // Arrange
        SensorCategory category = SensorCategory.AirQuality;

        // Act
        string result = MqttTelemetryCategories.GetName(category);

        // Assert
        Assert.Equal("air-quality", result);
    }

    [Fact]
    public void GetName_ReturnsLight_WhenCategoryIsLight()
    {
        // Arrange
        SensorCategory category = SensorCategory.Light;

        // Act
        string result = MqttTelemetryCategories.GetName(category);

        // Assert
        Assert.Equal("light", result);
    }

    [Fact]
    public void GetName_ReturnsSoil_WhenCategoryIsSoil()
    {
        // Arrange
        SensorCategory category = SensorCategory.Soil;

        // Act
        string result = MqttTelemetryCategories.GetName(category);

        // Assert
        Assert.Equal("soil", result);
    }

    [Fact]
    public void GetName_ThrowsArgumentOutOfRangeException_WhenCategoryIsUnsupported()
    {
        // Arrange
        SensorCategory category = (SensorCategory)999;

        // Act
        Action act = () => MqttTelemetryCategories.GetName(category);

        // Assert
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("category", exception.ParamName);
    }
}
