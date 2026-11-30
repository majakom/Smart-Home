using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Domain.Tests.Measurements;

public class AirQualityMeasurementTests
{
    [Fact]
    public void Constructor_CreatesMeasurement_WhenArgumentsAreValid()
    {
        // Arrange
        SourceMessageId sourceMessageId = new(42);
        SensorId sensorId = new(Guid.NewGuid());
        DateTime measuredAtUtc = new(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc);
        DateTime receivedAtUtc = new(2026, 6, 6, 12, 0, 1, DateTimeKind.Utc);
        decimal pm25MicrogramsPerCubicMeter = 12.5m;
        decimal pm10MicrogramsPerCubicMeter = 25.5m;

        // Act
        AirQualityMeasurement measurement = new(
            sourceMessageId,
            sensorId,
            measuredAtUtc,
            receivedAtUtc,
            pm25MicrogramsPerCubicMeter,
            pm10MicrogramsPerCubicMeter
        );

        // Assert
        Assert.False(measurement.Id.IsEmpty);
        Assert.Equal(sourceMessageId, measurement.SourceMessageId);
        Assert.Equal(sensorId, measurement.SensorId);
        Assert.Equal(measuredAtUtc, measurement.MeasuredAtUtc);
        Assert.Equal(receivedAtUtc, measurement.ReceivedAtUtc);
        Assert.Equal(pm25MicrogramsPerCubicMeter, measurement.Pm25MicrogramsPerCubicMeter);
        Assert.Equal(pm10MicrogramsPerCubicMeter, measurement.Pm10MicrogramsPerCubicMeter);
    }

    [Fact]
    public void Constructor_SetsMeasurementsToNull_WhenOptionalArgumentsAreOmitted()
    {
        // Arrange
        SourceMessageId sourceMessageId = new(42);
        SensorId sensorId = SensorId.New();
        DateTime measuredAtUtc = new(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc);
        DateTime receivedAtUtc = new(2026, 6, 6, 12, 0, 1, DateTimeKind.Utc);

        // Act
        AirQualityMeasurement measurement = new(
            sourceMessageId,
            sensorId,
            measuredAtUtc,
            receivedAtUtc
        );

        // Assert
        Assert.Null(measurement.Pm25MicrogramsPerCubicMeter);
        Assert.Null(measurement.Pm10MicrogramsPerCubicMeter);
    }

    [Fact]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenSourceMessageIdIsZero()
    {
        // Arrange
        SourceMessageId sourceMessageId = new(0);

        // Act
        Action act = () => CreateMeasurement(sourceMessageId: sourceMessageId);

        // Assert
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("sourceMessageId", exception.ParamName);
    }

    [Fact]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenSourceMessageIdIsNegative()
    {
        // Arrange
        SourceMessageId sourceMessageId = new(-1);

        // Act
        Action act = () => CreateMeasurement(sourceMessageId: sourceMessageId);

        // Assert
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("sourceMessageId", exception.ParamName);
    }

    [Fact]
    public void Constructor_ThrowsArgumentException_WhenSensorIdIsEmpty()
    {
        // Arrange
        SensorId sensorId = default;

        // Act
        Action act = () => CreateMeasurement(sensorId: sensorId);

        // Assert
        ArgumentException exception = Assert.Throws<ArgumentException>(act);
        Assert.Equal("sensorId", exception.ParamName);
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Constructor_ThrowsArgumentException_WhenMeasuredAtUtcIsNotUtc(DateTimeKind kind)
    {
        // Arrange
        DateTime measuredAt = new(2026, 6, 6, 12, 0, 0, kind);

        // Act
        Action act = () => CreateMeasurement(measuredAtUtc: measuredAt);

        // Assert
        ArgumentException exception = Assert.Throws<ArgumentException>(act);
        Assert.Equal("measuredAtUtc", exception.ParamName);
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Constructor_ThrowsArgumentException_WhenReceivedAtUtcIsNotUtc(DateTimeKind kind)
    {
        // Arrange
        DateTime receivedAt = new(2026, 6, 6, 12, 0, 0, kind);

        // Act
        Action act = () => CreateMeasurement(receivedAtUtc: receivedAt);

        // Assert
        ArgumentException exception = Assert.Throws<ArgumentException>(act);
        Assert.Equal("receivedAtUtc", exception.ParamName);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenPm25IsOutsideValidRange(
        double concentration)
    {
        // Arrange
        decimal pm25MicrogramsPerCubicMeter = (decimal)concentration;

        // Act
        Action act = () => CreateMeasurement(
            pm25MicrogramsPerCubicMeter: pm25MicrogramsPerCubicMeter
        );

        // Assert
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("pm25MicrogramsPerCubicMeter", exception.ParamName);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenPm10IsOutsideValidRange(
        double concentration)
    {
        // Arrange
        decimal pm10MicrogramsPerCubicMeter = (decimal)concentration;

        // Act
        Action act = () => CreateMeasurement(
            pm10MicrogramsPerCubicMeter: pm10MicrogramsPerCubicMeter
        );

        // Assert
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("pm10MicrogramsPerCubicMeter", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999.9)]
    public void Constructor_AcceptsPm25_WhenValueIsAtValidBoundary(double concentration)
    {
        // Arrange
        decimal pm25MicrogramsPerCubicMeter = (decimal)concentration;

        // Act
        AirQualityMeasurement measurement = CreateMeasurement(
            pm25MicrogramsPerCubicMeter: pm25MicrogramsPerCubicMeter
        );

        // Assert
        Assert.Equal(pm25MicrogramsPerCubicMeter, measurement.Pm25MicrogramsPerCubicMeter);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999.9)]
    public void Constructor_AcceptsPm10_WhenValueIsAtValidBoundary(double concentration)
    {
        // Arrange
        decimal pm10MicrogramsPerCubicMeter = (decimal)concentration;

        // Act
        AirQualityMeasurement measurement = CreateMeasurement(
            pm10MicrogramsPerCubicMeter: pm10MicrogramsPerCubicMeter
        );

        // Assert
        Assert.Equal(pm10MicrogramsPerCubicMeter, measurement.Pm10MicrogramsPerCubicMeter);
    }

    private static AirQualityMeasurement CreateMeasurement(
        SourceMessageId? sourceMessageId = null,
        SensorId? sensorId = null,
        DateTime? measuredAtUtc = null,
        DateTime? receivedAtUtc = null,
        decimal? pm25MicrogramsPerCubicMeter = null,
        decimal? pm10MicrogramsPerCubicMeter = null)
    {
        return new AirQualityMeasurement(
            sourceMessageId ?? new SourceMessageId(42),
            sensorId ?? SensorId.New(),
            measuredAtUtc ?? new DateTime(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc),
            receivedAtUtc ?? new DateTime(2026, 6, 6, 12, 0, 1, DateTimeKind.Utc),
            pm25MicrogramsPerCubicMeter,
            pm10MicrogramsPerCubicMeter
        );
    }
}
