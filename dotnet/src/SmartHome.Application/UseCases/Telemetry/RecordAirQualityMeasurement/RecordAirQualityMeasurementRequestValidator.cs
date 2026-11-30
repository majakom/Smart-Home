using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;

namespace SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;

public sealed class RecordAirQualityMeasurementRequestValidator
{
    private readonly TelemetryRequestValidator _telemetryRequestValidator;

    public RecordAirQualityMeasurementRequestValidator(
        TelemetryRequestValidator telemetryRequestValidator
    )
    {
        _telemetryRequestValidator = telemetryRequestValidator;
    }

    public TelemetryRejectionReason? Validate(
        RecordAirQualityMeasurementRequest request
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

        if (request.Pm25MicrogramsPerCubicMeter is < 0m or > 999.9m)
            return TelemetryRejectionReason.InvalidMeasurementData;

        if (request.Pm10MicrogramsPerCubicMeter is < 0m or > 999.9m)
            return TelemetryRejectionReason.InvalidMeasurementData;

        return null;
    }
}
