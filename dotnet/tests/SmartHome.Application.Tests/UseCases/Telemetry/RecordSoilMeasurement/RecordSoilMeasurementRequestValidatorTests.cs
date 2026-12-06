using SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Tests.UseCases.Telemetry.RecordSoilMeasurement;

public class RecordSoilMeasurementRequestValidatorTests
{
    private readonly TelemetryRequestValidator _telemetryRequestValidator = new();
    private readonly RecordSoilMeasurementRequestValidator _validator;

    public RecordSoilMeasurementRequestValidatorTests()
    {
        _validator = new RecordSoilMeasurementRequestValidator(_telemetryRequestValidator);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenRequestIsValid()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest();

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ThrowsArgumentNullException_WhenRequestIsNull()
    {
        // Arrange
        RecordSoilMeasurementRequest? request = null;

        // Act
        Action act = () => _validator.Validate(request!);

        // Assert
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(act);
        Assert.Equal("request", exception.ParamName);
    }

    [Fact]
    public void Validate_ReturnsInvalidSourceMessageId_WhenSourceMessageIdIsNotPositive()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest(
            sourceMessageId: new SourceMessageId(0)
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidSourceMessageId, result);
    }

    [Fact]
    public void Validate_ReturnsInvalidDeviceId_WhenDeviceIdIsEmpty()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest() with
        {
            DeviceId = default
        };

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidDeviceId, result);
    }

    [Fact]
    public void Validate_ReturnsInvalidSensorId_WhenSensorIdIsEmpty()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest() with
        {
            SensorId = default
        };

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidSensorId, result);
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Validate_ReturnsInvalidMeasuredAtUtc_WhenTimestampIsNotUtc(
        DateTimeKind kind)
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest(
            measuredAtUtc: new(2026, 6, 6, 12, 0, 0, kind)
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidMeasuredAtUtc, result);
    }

    [Fact]
    public void Validate_ReturnsInvalidMeasuredAtUtc_WhenTimestampIsDefault()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest() with
        {
            MeasuredAtUtc = default
        };

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidMeasuredAtUtc, result);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void Validate_ReturnsInvalidMeasurementData_WhenMoistureIsOutsideValidRange(double moisture)
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest(
            moisturePercent: (decimal)moisture
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidMeasurementData, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void Validate_ReturnsNull_WhenMoistureIsAtValidBoundary(double moisture)
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest(
            moisturePercent: (decimal)moisture
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenMoistureIsNull()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest(
            moisturePercent: null
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenTemperatureIsNull()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest(
            temperatureCelsius: null
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    private static RecordSoilMeasurementRequest CreateRequest(
        SourceMessageId? sourceMessageId = null,
        SensorId? sensorId = null,
        DeviceId? deviceId = null,
        DateTime? measuredAtUtc = null,
        decimal? temperatureCelsius = 21.5m,
        decimal? moisturePercent = 50m)
    {
        return new RecordSoilMeasurementRequest(
            sourceMessageId ?? new SourceMessageId(1),
            sensorId ?? SensorId.New(),
            deviceId ?? DeviceId.New(),
            measuredAtUtc ?? new DateTime(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc),
            temperatureCelsius,
            moisturePercent
        );
    }
}
