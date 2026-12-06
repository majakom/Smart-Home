using SmartHome.Application.Abstractions.Devices;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;

public sealed class RecordSoilMeasurementUseCase
{
    private readonly TelemetrySourceValidator _telemetrySourceValidator;
    private readonly RecordSoilMeasurementRequestValidator _requestValidator;
    private readonly ISoilMeasurementWriter _measurementWriter;
    private readonly IDevicePresenceWriter _devicePresenceWriter;
    private readonly TimeProvider _timeProvider;

    public RecordSoilMeasurementUseCase(
        TelemetrySourceValidator telemetrySourceValidator,
        RecordSoilMeasurementRequestValidator requestValidator,
        ISoilMeasurementWriter measurementWriter,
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

    public async Task<RecordSoilMeasurementResult> ExecuteAsync(
        RecordSoilMeasurementRequest request,
        CancellationToken cancellationToken = default
    )
    {
        // 1. Validate Request
        TelemetryRejectionReason? requestRejection = _requestValidator.Validate(request);

        if (requestRejection is TelemetryRejectionReason reason)
            return RecordSoilMeasurementResult.Rejected(reason);

        // 2. Validate Telemetry Source (Device + Sensor)
        TelemetrySourceValidationResult validation = await _telemetrySourceValidator.ValidateAsync(
            request.SensorId,
            request.DeviceId,
            SensorCategory.Soil,
            cancellationToken
        );

        if (validation.RejectionReason is TelemetryRejectionReason rejectionReason)
            return RecordSoilMeasurementResult.Rejected(rejectionReason);

        // 3. Create domain entity
        DateTime receivedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;

        SoilMeasurement measurement = new SoilMeasurement(
            request.SourceMessageId,
            request.SensorId,
            request.MeasuredAtUtc,
            receivedAtUtc,
            request.TemperatureCelsius,
            request.MoisturePercent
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
            return RecordSoilMeasurementResult.Duplicate();

        return RecordSoilMeasurementResult.Recorded(measurement.Id);
    }
}
