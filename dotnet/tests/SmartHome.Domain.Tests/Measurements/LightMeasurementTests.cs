using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Domain.Tests.Measurements;

public class LightMeasurementTests
{
    [Fact]
    public void Constructor_CreatesMeasurement_WhenArgumentsAreValid()
    {
        // Arrange
        SourceMessageId sourceMessageId = new(42);
        SensorId sensorId = new(Guid.NewGuid());
        DateTime measuredAtUtc = new(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc);
        DateTime receivedAtUtc = new(2026, 6, 6, 12, 0, 1, DateTimeKind.Utc);
        decimal illuminanceLux = 250.75m;

        // Act
        LightMeasurement measurement = new(
            sourceMessageId,
            sensorId,
            measuredAtUtc,
            receivedAtUtc,
            illuminanceLux
        );

        // Assert
        Assert.False(measurement.Id.IsEmpty);
        Assert.Equal(sourceMessageId, measurement.SourceMessageId);
        Assert.Equal(sensorId, measurement.SensorId);
        Assert.Equal(measuredAtUtc, measurement.MeasuredAtUtc);
        Assert.Equal(receivedAtUtc, measurement.ReceivedAtUtc);
        Assert.Equal(illuminanceLux, measurement.IlluminanceLux);
    }

    [Fact]
    public void Constructor_SetsIlluminanceToNull_WhenOptionalArgumentIsOmitted()
    {
        // Arrange
        SourceMessageId sourceMessageId = new(42);
        SensorId sensorId = SensorId.New();
        DateTime measuredAtUtc = new(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc);
        DateTime receivedAtUtc = new(2026, 6, 6, 12, 0, 1, DateTimeKind.Utc);

        // Act
        LightMeasurement measurement = new(
            sourceMessageId,
            sensorId,
            measuredAtUtc,
            receivedAtUtc
        );

        // Assert
        Assert.Null(measurement.IlluminanceLux);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenSourceMessageIdIsNotPositive(
        long sourceMessageIdValue)
    {
        // Arrange
        SourceMessageId sourceMessageId = new(sourceMessageIdValue);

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
    [InlineData(120000.01)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenIlluminanceIsOutsideValidRange(
        double illuminance)
    {
        // Arrange
        decimal illuminanceLux = (decimal)illuminance;

        // Act
        Action act = () => CreateMeasurement(illuminanceLux: illuminanceLux);

        // Assert
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("illuminanceLux", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(120000)]
    public void Constructor_AcceptsIlluminance_WhenValueIsAtValidBoundary(double illuminance)
    {
        // Arrange
        decimal illuminanceLux = (decimal)illuminance;

        // Act
        LightMeasurement measurement = CreateMeasurement(illuminanceLux: illuminanceLux);

        // Assert
        Assert.Equal(illuminanceLux, measurement.IlluminanceLux);
    }

    private static LightMeasurement CreateMeasurement(
        SourceMessageId? sourceMessageId = null,
        SensorId? sensorId = null,
        DateTime? measuredAtUtc = null,
        DateTime? receivedAtUtc = null,
        decimal? illuminanceLux = null)
    {
        return new LightMeasurement(
            sourceMessageId ?? new SourceMessageId(42),
            sensorId ?? SensorId.New(),
            measuredAtUtc ?? new DateTime(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc),
            receivedAtUtc ?? new DateTime(2026, 6, 6, 12, 0, 1, DateTimeKind.Utc),
            illuminanceLux
        );
    }
}
