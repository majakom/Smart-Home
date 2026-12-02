using SmartHome.Application.UseCases.Telemetry.RecordLightMeasurement;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Tests.UseCases.Telemetry.RecordLightMeasurement;

public class RecordLightMeasurementRequestValidatorTests
{
    private readonly TelemetryRequestValidator _telemetryRequestValidator = new();
    private readonly RecordLightMeasurementRequestValidator _validator;

    public RecordLightMeasurementRequestValidatorTests()
    {
        _validator = new RecordLightMeasurementRequestValidator(_telemetryRequestValidator);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenRequestIsValid()
    {
        // Arrange
        RecordLightMeasurementRequest request = CreateRequest();

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ThrowsArgumentNullException_WhenRequestIsNull()
    {
        // Arrange
        RecordLightMeasurementRequest? request = null;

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
        RecordLightMeasurementRequest request = CreateRequest(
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
        RecordLightMeasurementRequest request = CreateRequest() with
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
        RecordLightMeasurementRequest request = CreateRequest() with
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
        RecordLightMeasurementRequest request = CreateRequest(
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
        RecordLightMeasurementRequest request = CreateRequest() with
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
    [InlineData(120000.01)]
    public void Validate_ReturnsInvalidMeasurementData_WhenIlluminanceIsOutsideValidRange(double illuminanceLux)
    {
        // Arrange
        RecordLightMeasurementRequest request = CreateRequest(
            illuminanceLux: (decimal)illuminanceLux
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Equal(TelemetryRejectionReason.InvalidMeasurementData, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(120000)]
    public void Validate_ReturnsNull_WhenIlluminanceIsAtValidBoundary(double illuminanceLux)
    {
        // Arrange
        RecordLightMeasurementRequest request = CreateRequest(
            illuminanceLux: (decimal)illuminanceLux
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Validate_ReturnsNull_WhenIlluminanceIsNull()
    {
        // Arrange
        RecordLightMeasurementRequest request = CreateRequest(
            illuminanceLux: null
        );

        // Act
        TelemetryRejectionReason? result = _validator.Validate(request);

        // Assert
        Assert.Null(result);
    }

    private static RecordLightMeasurementRequest CreateRequest(
        SourceMessageId? sourceMessageId = null,
        SensorId? sensorId = null,
        DeviceId? deviceId = null,
        DateTime? measuredAtUtc = null,
        decimal? illuminanceLux = 50m)
    {
        return new RecordLightMeasurementRequest(
            sourceMessageId ?? new SourceMessageId(1),
            sensorId ?? SensorId.New(),
            deviceId ?? DeviceId.New(),
            measuredAtUtc ?? new DateTime(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc),
            illuminanceLux
        );
    }
}