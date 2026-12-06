using NSubstitute;
using SmartHome.Application.Abstractions.Sensors;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Telemetry.GetSensorSoilMeasurements;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Tests.UseCases.Telemetry.GetSensorSoilMeasurements;

public class GetSensorSoilMeasurementsUseCaseTests
{
    private readonly ISensorReader _sensorReader;
    private readonly ISoilMeasurementReader _measurementReader;
    private readonly TelemetryQueryValidator _queryValidator;
    private readonly TelemetryQuerySensorValidator _sensorValidator;
    private readonly GetSensorSoilMeasurementsUseCase _useCase;

    public GetSensorSoilMeasurementsUseCaseTests()
    {
        _sensorReader = Substitute.For<ISensorReader>();
        _measurementReader = Substitute.For<ISoilMeasurementReader>();
        
        _queryValidator = new TelemetryQueryValidator();
        _sensorValidator = new TelemetryQuerySensorValidator(_sensorReader);
        
        _useCase = new GetSensorSoilMeasurementsUseCase(
            _measurementReader,
            _queryValidator,
            _sensorValidator
        );
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsFailure_WhenQueryIsInvalid()
    {
        // Arrange
        GetSensorSoilMeasurementsRequest request = CreateRequest() with
        {
            FromUtc = default
        };

        // Act
        GetSensorSoilMeasurementsResult result = await _useCase.ExecuteAsync(request);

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
        GetSensorSoilMeasurementsRequest request = CreateRequest();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult<Sensor?>(null));

        // Act
        GetSensorSoilMeasurementsResult result = await _useCase.ExecuteAsync(request);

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

        GetSensorSoilMeasurementsRequest request = CreateRequest(sensor.Id);

        _sensorReader.GetByIdAsync(
            request.SensorId,
            Arg.Any<CancellationToken>()
        ).Returns(Task.FromResult<Sensor?>(sensor));

        // Act
        GetSensorSoilMeasurementsResult result = await _useCase.ExecuteAsync(request);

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

        GetSensorSoilMeasurementsRequest request = CreateRequest(sensor.Id);

        CancellationToken cancellationToken = new();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            cancellationToken
        ).Returns(Task.FromResult<Sensor?>(sensor));

        IReadOnlyList<SoilMeasurement> measurements = new List<SoilMeasurement>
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
        GetSensorSoilMeasurementsResult result = await _useCase.ExecuteAsync(request, cancellationToken);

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

        GetSensorSoilMeasurementsRequest request = CreateRequest(sensor.Id);

        CancellationToken cancellationToken = new();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            cancellationToken
        ).Returns(Task.FromResult<Sensor?>(sensor));

        IReadOnlyList<SoilMeasurement> measurements = Array.Empty<SoilMeasurement>();

        _measurementReader.GetBySensorIdAsync(
            request.SensorId,
            request.FromUtc,
            request.ToUtc,
            request.Limit,
            cancellationToken
        ).Returns(Task.FromResult(measurements));

        // Act
        GetSensorSoilMeasurementsResult result = await _useCase.ExecuteAsync(request, cancellationToken);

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

        GetSensorSoilMeasurementsRequest request = CreateRequest(sensor.Id);

        CancellationToken cancellationToken = new();

        _sensorReader.GetByIdAsync(
            request.SensorId,
            cancellationToken
        ).Returns(Task.FromResult<Sensor?>(sensor));

        IReadOnlyList<SoilMeasurement> measurements = Array.Empty<SoilMeasurement>();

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
            SensorCategory.Soil,
            "Sensor Name",
            "Sensor Model"
        );
    }

    private static SoilMeasurement CreateMeasurement(
        SensorId sensorId,
        int minute)
    {
        DateTime measuredAtUtc = new(
            2026, 6, 6, 12, minute, 0, DateTimeKind.Utc
        );

        return new SoilMeasurement(
            new SourceMessageId(minute),
            sensorId,
            measuredAtUtc,
            measuredAtUtc.AddMinutes(1),
            21.5m,
            50m
        );
    }

    private static GetSensorSoilMeasurementsRequest CreateRequest(
        SensorId? sensorId = null,
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        int limit = 100)
    {
        return new GetSensorSoilMeasurementsRequest(
            sensorId ?? SensorId.New(),
            fromUtc ?? new DateTime(2026, 6, 6, 12, 0, 0, DateTimeKind.Utc),
            toUtc ?? new DateTime(2026, 6, 6, 13, 0, 0, DateTimeKind.Utc),
            limit
        );
    }    
}
