using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;

namespace SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;

public sealed class RecordSoilMeasurementRequestValidator
{
    private readonly TelemetryRequestValidator _telemetryRequestValidator;

    public RecordSoilMeasurementRequestValidator(
        TelemetryRequestValidator telemetryRequestValidator
    )
    {
        _telemetryRequestValidator = telemetryRequestValidator;
    }

    public TelemetryRejectionReason? Validate(
        RecordSoilMeasurementRequest request
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        TelemetryRejectionReason? commonRejection =
            _telemetryRequestValidator.Validate(
                request.SourceMessageId,
                request.DeviceId,
                request.SensorId,
                request.MeasuredAtUtc
            );

        if (commonRejection is not null)
            return commonRejection;

        if (request.MoisturePercent is < 0m or > 100m)
            return TelemetryRejectionReason.InvalidMeasurementData;

        return null;
    }
}