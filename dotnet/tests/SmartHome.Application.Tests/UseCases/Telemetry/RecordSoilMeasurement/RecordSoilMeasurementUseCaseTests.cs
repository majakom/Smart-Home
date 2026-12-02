using NSubstitute;
using SmartHome.Application.Abstractions.Devices;
using SmartHome.Application.Abstractions.Sensors;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Tests.UseCases.Telemetry.RecordSoilMeasurement;

public class RecordSoilMeasurementUseCaseTests
{
    private readonly ISensorReader _sensorReader;
    private readonly IDeviceReader _deviceReader;
    private readonly IDevicePresenceWriter _devicePresenceWriter;
    private readonly ISoilMeasurementWriter _measurementWriter;
    private readonly TimeProvider _timeProvider;
    private readonly TelemetrySourceValidator _telemetrySourceValidator;
    private readonly RecordSoilMeasurementRequestValidator _requestValidator;
    private readonly RecordSoilMeasurementUseCase _useCase;

    public RecordSoilMeasurementUseCaseTests()
    {
        _sensorReader = Substitute.For<ISensorReader>();
        _deviceReader = Substitute.For<IDeviceReader>();
        _devicePresenceWriter = Substitute.For<IDevicePresenceWriter>();
        _measurementWriter = Substitute.For<ISoilMeasurementWriter>();

        _timeProvider = new FixedTimeProvider(
            new DateTimeOffset(2026, 6, 6, 12, 0, 0, TimeSpan.Zero)
        );

        _telemetrySourceValidator = new TelemetrySourceValidator(_sensorReader, _deviceReader);
        _requestValidator = new RecordSoilMeasurementRequestValidator(new TelemetryRequestValidator());

        _useCase = new RecordSoilMeasurementUseCase(
            _telemetrySourceValidator,
            _requestValidator,
            _measurementWriter,
            _devicePresenceWriter,
            _timeProvider
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsRejected_WhenRequestIsInvalid()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest(
            sourceMessageId: new SourceMessageId(0)
        );

        // Act
        RecordSoilMeasurementResult result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(TelemetryOutcome.Rejected, result.Outcome);
        Assert.Equal(TelemetryRejectionReason.InvalidSourceMessageId, result.RejectionReason);
        Assert.Null(result.MeasurementId);

        await _sensorReader.DidNotReceive().GetByIdAsync(
            Arg.Any<SensorId>(),
            Arg.Any<CancellationToken>()
        );

        await _deviceReader.DidNotReceive().GetByIdAsync(
            Arg.Any<DeviceId>(),
            Arg.Any<CancellationToken>()
        );

        await _measurementWriter.DidNotReceive().TryAddAsync(
            Arg.Any<SoilMeasurement>(),
            Arg.Any<CancellationToken>()
        );

        await _devicePresenceWriter.DidNotReceive().MarkAsSeenAsync(
            Arg.Any<DeviceId>(),
            Arg.Any<DateTime>(),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsRejected_WhenTelemetrySourceIsInvalid()
    {
        // Arrange
        RecordSoilMeasurementRequest request = CreateRequest();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult<Sensor?>(null));

        // Act
        RecordSoilMeasurementResult result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(TelemetryOutcome.Rejected, result.Outcome);
        Assert.Equal(TelemetryRejectionReason.SensorNotFound, result.RejectionReason);
        Assert.Null(result.MeasurementId);

        await _measurementWriter.DidNotReceive().TryAddAsync(
            Arg.Any<SoilMeasurement>(),
            Arg.Any<CancellationToken>()
        );

        await _devicePresenceWriter.DidNotReceive().MarkAsSeenAsync(
            Arg.Any<DeviceId>(),
            Arg.Any<DateTime>(),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsDuplicate_WhenMeasurementAlreadyExists()
    {
        // Arrange
        Device device = CreateDevice();
        Sensor sensor = CreateSensor(device.Id);

        RecordSoilMeasurementRequest request = CreateRequest(
            deviceId: device.Id,
            sensorId: sensor.Id
        );
        ConfigureValidSource(device, sensor);

        _measurementWriter.TryAddAsync(
            Arg.Any<SoilMeasurement>(),
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult(false));

        DateTime expectedReceivedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;

        // Act
        RecordSoilMeasurementResult result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(TelemetryOutcome.Duplicate, result.Outcome);
        Assert.Null(result.RejectionReason);
        Assert.Null(result.MeasurementId);

        await _measurementWriter.Received(1).TryAddAsync(
            Arg.Any<SoilMeasurement>(),
            Arg.Any<CancellationToken>()
        );

        await _devicePresenceWriter.Received(1).MarkAsSeenAsync(
            request.DeviceId,
            expectedReceivedAtUtc,
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsRecorded_WhenMeasurementIsSuccessfullyAdded()
    {
        // Arrange
        Device device = CreateDevice();
        Sensor sensor = CreateSensor(device.Id);

        RecordSoilMeasurementRequest request = CreateRequest(
            deviceId: device.Id,
            sensorId: sensor.Id
        );
        ConfigureValidSource(device, sensor);

        SoilMeasurement? writtenMeasurement = null;
        CancellationToken cancellationToken = new();

        _measurementWriter.TryAddAsync(
            Arg.Do<SoilMeasurement>(measurement =>
                writtenMeasurement = measurement),
            cancellationToken
        ).Returns(Task.FromResult(true));

        DateTime expectedReceivedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;

        // Act
        RecordSoilMeasurementResult result = await _useCase.ExecuteAsync(request, cancellationToken);

        // Assert
        Assert.Equal(TelemetryOutcome.Recorded, result.Outcome);
        Assert.Null(result.RejectionReason);
        Assert.NotNull(result.MeasurementId);

        SoilMeasurement measurement = Assert.IsType<SoilMeasurement>(
            writtenMeasurement
        );
        Assert.Equal(result.MeasurementId, measurement.Id);
        Assert.Equal(request.SourceMessageId, measurement.SourceMessageId);
        Assert.Equal(request.SensorId, measurement.SensorId);
        Assert.Equal(request.MeasuredAtUtc, measurement.MeasuredAtUtc);
        Assert.Equal(expectedReceivedAtUtc, measurement.ReceivedAtUtc);
        Assert.Equal(request.TemperatureCelsius, measurement.TemperatureCelsius);
        Assert.Equal(request.MoisturePercent, measurement.MoisturePercent);

        await _measurementWriter.Received(1).TryAddAsync(
            Arg.Any<SoilMeasurement>(),
            cancellationToken
        );

        await _devicePresenceWriter.Received(1).MarkAsSeenAsync(
            request.DeviceId,
            expectedReceivedAtUtc,
            cancellationToken
        );
    }

    [Fact]
    public async Task ExecuteAsync_PassesCancellationTokenToDependencies_WhenRequestIsValid()
    {
        // Arrange
        Device device = CreateDevice();
        Sensor sensor = CreateSensor(device.Id);

        RecordSoilMeasurementRequest request = CreateRequest(
            deviceId: device.Id,
            sensorId: sensor.Id
        );
        ConfigureValidSource(device, sensor);

        _measurementWriter.TryAddAsync(
            Arg.Any<SoilMeasurement>(),
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult(true));

        CancellationToken cancellationToken = new();

        // Act
        await _useCase.ExecuteAsync(request, cancellationToken);

        // Assert
        await _sensorReader.Received(1).GetByIdAsync(
            sensor.Id,
            cancellationToken
        );

        await _deviceReader.Received(1).GetByIdAsync(
            device.Id,
            cancellationToken
        );

        await _measurementWriter.Received(1).TryAddAsync(
            Arg.Any<SoilMeasurement>(),
            cancellationToken
        );

        await _devicePresenceWriter.Received(1).MarkAsSeenAsync(
            request.DeviceId,
            _timeProvider.GetUtcNow().UtcDateTime,
            cancellationToken
        );
    }

    private static Device CreateDevice()
    {
        return new Device(
            "Device Name",
            "Device Model"
        );
    }

    private static Sensor CreateSensor(DeviceId deviceId)
    {
        return new Sensor(
            deviceId,
            SensorCategory.Soil,
            "Sensor Name",
            "Sensor Model"
        );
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

    private void ConfigureValidSource(Device device, Sensor sensor)
    {
        _sensorReader.GetByIdAsync(
            sensor.Id,
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult<Sensor?>(sensor));

        _deviceReader.GetByIdAsync(
            device.Id,
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult<Device?>(device));
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow()
        {
            return _utcNow;
        }
    }
}
