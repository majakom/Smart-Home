using SmartHome.Application.Abstractions.Devices;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;

public sealed class RecordAirQualityMeasurementUseCase
{
    private readonly TelemetrySourceValidator _telemetrySourceValidator;
    private readonly RecordAirQualityMeasurementRequestValidator _requestValidator;
    private readonly IAirQualityMeasurementWriter _measurementWriter;
    private readonly IDevicePresenceWriter _devicePresenceWriter;
    private readonly TimeProvider _timeProvider;

    public RecordAirQualityMeasurementUseCase(
        TelemetrySourceValidator telemetrySourceValidator,
        RecordAirQualityMeasurementRequestValidator requestValidator,
        IAirQualityMeasurementWriter measurementWriter,
        IDevicePresenceWriter devicePresenceWriter,
        TimeProvider timeProvider
    )
    {
        _telemetrySourceValidator = telemetrySourceValidator;
        _requestValidator = requestValidator;
        _measurementWriter = measurementWriter;
        _devicePresenceWriter = devicePresenceWriter;
        _timeProvider = timeProvider;
    }

    public async Task<RecordAirQualityMeasurementResult> ExecuteAsync(
        RecordAirQualityMeasurementRequest request,
        CancellationToken cancellationToken = default
    )
    {
        // 1. Validate Request
        TelemetryRejectionReason? requestRejection = _requestValidator.Validate(request);

        if (requestRejection is TelemetryRejectionReason reason)
            return RecordAirQualityMeasurementResult.Rejected(reason);

        // 2. Validate Telemetry Source (Device + Sensor)
        TelemetrySourceValidationResult validation = await _telemetrySourceValidator.ValidateAsync(
            request.SensorId,
            request.DeviceId,
            SensorCategory.AirQuality,
            cancellationToken
        );

        if (validation.RejectionReason is TelemetryRejectionReason rejectionReason)
            return RecordAirQualityMeasurementResult.Rejected(rejectionReason);

        // 3. Create domain entity
        DateTime receivedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;

        AirQualityMeasurement measurement = new AirQualityMeasurement(
            request.SourceMessageId,
            request.SensorId,
            request.MeasuredAtUtc,
            receivedAtUtc,
            request.Pm25MicrogramsPerCubicMeter,
            request.Pm10MicrogramsPerCubicMeter
        );

        // 4. Add measurement to db
        bool added = await _measurementWriter.TryAddAsync(
            measurement,
            cancellationToken
        );

        // 5. Mark device as seen
        await _devicePresenceWriter.MarkAsSeenAsync(
            request.DeviceId,
            receivedAtUtc,
            cancellationToken
        );

        // 6. Return result
        if (!added)
            return RecordAirQualityMeasurementResult.Duplicate();

        return RecordAirQualityMeasurementResult.Recorded(measurement.Id);
    }
}
