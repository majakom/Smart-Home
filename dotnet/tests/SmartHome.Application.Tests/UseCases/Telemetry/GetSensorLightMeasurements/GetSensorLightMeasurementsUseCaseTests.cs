using NSubstitute;
using SmartHome.Application.Abstractions.Sensors;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Telemetry.GetSensorLightMeasurements;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Tests.UseCases.Telemetry.GetSensorLightMeasurements;

public class GetSensorLightMeasurementsUseCaseTests
{
    private readonly ISensorReader _sensorReader;
    private readonly ILightMeasurementReader _measurementReader;
    private readonly TelemetryQueryValidator _queryValidator;
    private readonly TelemetryQuerySensorValidator _sensorValidator;
    private readonly GetSensorLightMeasurementsUseCase _useCase;

    public GetSensorLightMeasurementsUseCaseTests()
    {
        _sensorReader = Substitute.For<ISensorReader>();
        _measurementReader = Substitute.For<ILightMeasurementReader>();
        
        _queryValidator = new TelemetryQueryValidator();
        _sensorValidator = new TelemetryQuerySensorValidator(_sensorReader);
        
        _useCase = new GetSensorLightMeasurementsUseCase(
            _measurementReader,
            _queryValidator,
            _sensorValidator
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsFailure_WhenQueryIsInvalid()
    {
        // Arrange
        GetSensorLightMeasurementsRequest request = CreateRequest() with
        {
            FromUtc = default
        };

        // Act
        GetSensorLightMeasurementsResult result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(TelemetryQueryOutcome.Failed, result.Outcome);
        Assert.Equal(TelemetryQueryFailureReason.InvalidFromUtc, result.FailureReason);
        Assert.Empty(result.Measurements);

        await _sensorReader.DidNotReceive().GetByIdAsync(
            Arg.Any<SensorId>(),
            Arg.Any<CancellationToken>()
        );

        await _measurementReader.DidNotReceive().GetBySensorIdAsync(
            Arg.Any<SensorId>(),
            Arg.Any<DateTime>(),
            Arg.Any<DateTime>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsFailure_WhenSensorDoesNotExist()
    {
        // Arrange
        GetSensorLightMeasurementsRequest request = CreateRequest();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult<Sensor?>(null));

        // Act
        GetSensorLightMeasurementsResult result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(TelemetryQueryOutcome.Failed, result.Outcome);
        Assert.Equal(TelemetryQueryFailureReason.SensorNotFound, result.FailureReason);
        Assert.Empty(result.Measurements);

        await _measurementReader.DidNotReceive().GetBySensorIdAsync(
            Arg.Any<SensorId>(),
            Arg.Any<DateTime>(),
            Arg.Any<DateTime>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsFailure_WhenSensorCategoryDoesNotMatch()
    {
        // Arrange
        Device device = CreateDevice();
        Sensor sensor = new Sensor(
            device.Id,
            SensorCategory.AirQuality,
            "Sensor Name",
            "Sensor Model"
        );

        GetSensorLightMeasurementsRequest request = CreateRequest(sensor.Id);

        _sensorReader.GetByIdAsync(
            request.SensorId,
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult<Sensor?>(sensor));

        // Act
        GetSensorLightMeasurementsResult result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(TelemetryQueryOutcome.Failed, result.Outcome);
        Assert.Equal(TelemetryQueryFailureReason.InvalidSensorCategory, result.FailureReason);
        Assert.Empty(result.Measurements);

        await _measurementReader.DidNotReceive().GetBySensorIdAsync(
            Arg.Any<SensorId>(),
            Arg.Any<DateTime>(),
            Arg.Any<DateTime>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsSuccessWithMeasurements_WhenQueryAndSensorAreValid()
    {
        // Arrange
        Device device = CreateDevice();
        Sensor sensor = CreateSensor(device.Id);

        GetSensorLightMeasurementsRequest request = CreateRequest(sensor.Id);

        CancellationToken cancellationToken = new();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            cancellationToken
        ).Returns(Task.FromResult<Sensor?>(sensor));

        IReadOnlyList<LightMeasurement> measurements = new List<LightMeasurement>
        {
            CreateMeasurement(sensor.Id, 10),
            CreateMeasurement(sensor.Id, 20),
            CreateMeasurement(sensor.Id, 30)
        };        

        _measurementReader.GetBySensorIdAsync(
            request.SensorId,
            request.FromUtc,
            request.ToUtc,
            request.Limit,
            cancellationToken
        ).Returns(Task.FromResult(measurements));

        // Act
        GetSensorLightMeasurementsResult result = await _useCase.ExecuteAsync(request, cancellationToken);

        // Assert
        Assert.Equal(TelemetryQueryOutcome.Succeeded, result.Outcome);
        Assert.Null(result.FailureReason);
        Assert.Equal(measurements, result.Measurements);

        await _measurementReader.Received(1).GetBySensorIdAsync(
            sensor.Id,
            request.FromUtc,
            request.ToUtc,
            request.Limit,
            cancellationToken
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsSuccessWithEmptyMeasurements_WhenReaderReturnsNoMeasurements()
    {
        // Arrange
        Device device = CreateDevice();
        Sensor sensor = CreateSensor(device.Id);

        GetSensorLightMeasurementsRequest request = CreateRequest(sensor.Id);

        CancellationToken cancellationToken = new();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            cancellationToken
        ).Returns(Task.FromResult<Sensor?>(sensor));

        IReadOnlyList<LightMeasurement> measurements = Array.Empty<LightMeasurement>();

        _measurementReader.GetBySensorIdAsync(
            request.SensorId,
            request.FromUtc,
            request.ToUtc,
            request.Limit,
            cancellationToken
        ).Returns(Task.FromResult(measurements));

        // Act
        GetSensorLightMeasurementsResult result = await _useCase.ExecuteAsync(request, cancellationToken);

        // Assert
        Assert.Equal(TelemetryQueryOutcome.Succeeded, result.Outcome);
        Assert.Null(result.FailureReason);
        Assert.Empty(result.Measurements);

        await _measurementReader.Received(1).GetBySensorIdAsync(
            sensor.Id,
            request.FromUtc,
            request.ToUtc,
            request.Limit,
            cancellationToken
        );
    }

    [Fact]
    public async Task ExecuteAsync_PassesCancellationTokenToDependencies_WhenRequestIsValid()
    {
        // Arrange
        Device device = CreateDevice();
        Sensor sensor = CreateSensor(device.Id);

        GetSensorLightMeasurementsRequest request = CreateRequest(sensor.Id);

        CancellationToken cancellationToken = new();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            cancellationToken
        ).Returns(Task.FromResult<Sensor?>(sensor));

        IReadOnlyList<LightMeasurement> measurements = Array.Empty<LightMeasurement>();

        _measurementReader.GetBySensorIdAsync(
            request.SensorId,
            request.FromUtc,
            request.ToUtc,
            request.Limit,
            cancellationToken
        ).Returns(Task.FromResult(measurements));

        // Act
        await _useCase.ExecuteAsync(request, cancellationToken);

        // Assert
        await _sensorReader.Received(1).GetByIdAsync(
            sensor.Id,
            cancellationToken
        );

        await _measurementReader.Received(1).GetBySensorIdAsync(
            sensor.Id,
            request.FromUtc,
            request.ToUtc,
            request.Limit,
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
            SensorCategory.Light,
            "Sensor Name",
            "Sensor Model"
        );
    }

    private static LightMeasurement CreateMeasurement(
        SensorId sensorId,
        int minute)
    {
        DateTime measuredAtUtc = new(
            2026, 6, 6, 12, minute, 0, DateTimeKind.Utc
        );

        return new LightMeasurement(
            new SourceMessageId(minute),
            sensorId,
            measuredAtUtc,
            measuredAtUtc.AddMinutes(1),
            100m
        );
    }

    private static GetSensorLightMeasurementsRequest CreateRequest(
        SensorId? sensorId = null,
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        int limit = 100)
    {
        return new GetSensorLightMeasurementsRequest(
            sensorId ?? SensorId.New(),
            fromUtc ?? new DateTime(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc),
            toUtc ?? new DateTime(2026, 6, 6, 13, 0, 0, DateTimeKind.Utc),
            limit
        );
    }    
}
