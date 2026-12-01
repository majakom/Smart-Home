using SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Tests.UseCases.Telemetry.RecordAirQualityMeasurement;

public class RecordAirQualityMeasurementRequestValidatorTests
{
    private readonly TelemetryRequestValidator _telemetryRequestValidator = new();
    private readonly RecordAirQualityMeasurementRequestValidator _validator;

    public RecordAirQualityMeasurementRequestValidatorTests()
    {
        _validator = new RecordAirQualityMeasurementRequestValidator(_telemetryRequestValidator);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenRequestIsValid()
    {
        // Arrange
        RecordAirQualityMeasurementRequest request = CreateRequest();

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ThrowsArgumentNullException_WhenRequestIsNull()
    {
        // Arrange
        RecordAirQualityMeasurementRequest? request = null;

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
        RecordAirQualityMeasurementRequest request = CreateRequest(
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
        RecordAirQualityMeasurementRequest request = CreateRequest() with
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
        RecordAirQualityMeasurementRequest request = CreateRequest() with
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
        RecordAirQualityMeasurementRequest request = CreateRequest(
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
        RecordAirQualityMeasurementRequest request = CreateRequest() with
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
    [InlineData(1000)]
    public void Validate_ReturnsInvalidMeasurementData_WhenPm25IsOutsideValidRange(double concentration)
    {
        // Arrange
        RecordAirQualityMeasurementRequest request = CreateRequest(
            pm25MicrogramsPerCubicMeter: (decimal)concentration
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidMeasurementData, result);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000)]
    public void Validate_ReturnsInvalidMeasurementData_WhenPm10IsOutsideValidRange(double concentration)
    {
        // Arrange
        RecordAirQualityMeasurementRequest request = CreateRequest(
            pm10MicrogramsPerCubicMeter: (decimal)concentration
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidMeasurementData, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999.9)]
    public void Validate_ReturnsNull_WhenPm25IsAtValidBoundary(double concentration)
    {
        // Arrange
        RecordAirQualityMeasurementRequest request = CreateRequest(
            pm25MicrogramsPerCubicMeter: (decimal)concentration
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999.9)]
    public void Validate_ReturnsNull_WhenPm10IsAtValidBoundary(double concentration)
    {
        // Arrange
        RecordAirQualityMeasurementRequest request = CreateRequest(
            pm10MicrogramsPerCubicMeter: (decimal)concentration
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenPm25IsNull()
    {
        // Arrange
        RecordAirQualityMeasurementRequest request = CreateRequest(
            pm25MicrogramsPerCubicMeter: null
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenPm10IsNull()
    {
        // Arrange
        RecordAirQualityMeasurementRequest request = CreateRequest(
            pm10MicrogramsPerCubicMeter: null
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }
    private static RecordAirQualityMeasurementRequest CreateRequest(
        SourceMessageId? sourceMessageId = null,
        SensorId? sensorId = null,
        DeviceId? deviceId = null,
        DateTime? measuredAtUtc = null,
        decimal? pm25MicrogramsPerCubicMeter = 21.5m,
        decimal? pm10MicrogramsPerCubicMeter = 50m)
    {
        return new RecordAirQualityMeasurementRequest(
            sourceMessageId ?? new SourceMessageId(1),
            sensorId ?? SensorId.New(),
            deviceId ?? DeviceId.New(),
            measuredAtUtc ?? new DateTime(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc),
            pm25MicrogramsPerCubicMeter,
            pm10MicrogramsPerCubicMeter
        );
    }
}
