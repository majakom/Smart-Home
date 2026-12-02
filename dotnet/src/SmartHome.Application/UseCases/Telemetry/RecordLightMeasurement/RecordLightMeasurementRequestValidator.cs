using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;

namespace SmartHome.Application.UseCases.Telemetry.RecordLightMeasurement;

public sealed class RecordLightMeasurementRequestValidator
{
    private readonly TelemetryRequestValidator _telemetryRequestValidator;

    public RecordLightMeasurementRequestValidator(
        TelemetryRequestValidator telemetryRequestValidator
    )
    {
        _telemetryRequestValidator = telemetryRequestValidator;
    }

    public TelemetryRejectionReason? Validate(
        RecordLightMeasurementRequest request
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

        if (request.IlluminanceLux is < 0m or > 120_000m)
            return TelemetryRejectionReason.InvalidMeasurementData;

        return null;
    }
}
