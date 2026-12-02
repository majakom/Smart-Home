using SmartHome.Application.Abstractions.Devices;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.RecordLightMeasurement;

public sealed class RecordLightMeasurementUseCase
{
    private readonly TelemetrySourceValidator _telemetrySourceValidator;
    private readonly RecordLightMeasurementRequestValidator _requestValidator;
    private readonly ILightMeasurementWriter _measurementWriter;
    private readonly IDevicePresenceWriter _devicePresenceWriter;
    private readonly TimeProvider _timeProvider;

    public RecordLightMeasurementUseCase(
        TelemetrySourceValidator telemetrySourceValidator,
        RecordLightMeasurementRequestValidator requestValidator,
        ILightMeasurementWriter measurementWriter,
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

    public async Task<RecordLightMeasurementResult> ExecuteAsync(
        RecordLightMeasurementRequest request,
        CancellationToken cancellationToken = default
    )
    {
        // 1. Validate Request
        TelemetryRejectionReason? requestRejection = _requestValidator.Validate(request);

        if (requestRejection is TelemetryRejectionReason reason)
            return RecordLightMeasurementResult.Rejected(reason);

        // 2. Validate Telemetry Source (Device + Sensor)
        TelemetrySourceValidationResult validation = await _telemetrySourceValidator.ValidateAsync(
            request.SensorId,
            request.DeviceId,
            SensorCategory.Light,
            cancellationToken
        );

        if (validation.RejectionReason is TelemetryRejectionReason rejectionReason)
            return RecordLightMeasurementResult.Rejected(rejectionReason);

        // 3. Create domain entity
        DateTime receivedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;

        LightMeasurement measurement = new LightMeasurement(
            request.SourceMessageId,
            request.SensorId,
            request.MeasuredAtUtc,
            receivedAtUtc,
            request.IlluminanceLux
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
            return RecordLightMeasurementResult.Duplicate();

        return RecordLightMeasurementResult.Recorded(measurement.Id);
    }
}
