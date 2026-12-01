using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Domain.Measurements;

namespace SmartHome.Application.UseCases.Telemetry.GetSensorAirQualityMeasurements;

public sealed record GetSensorAirQualityMeasurementsResult
{
    public TelemetryQueryOutcome Outcome { get; }
    public TelemetryQueryFailureReason? FailureReason { get; }
    public IReadOnlyList<AirQualityMeasurement> Measurements { get; }

    private GetSensorAirQualityMeasurementsResult(
        TelemetryQueryOutcome outcome,
        TelemetryQueryFailureReason? failureReason,
        IReadOnlyList<AirQualityMeasurement> measurements)
    {
        Outcome = outcome;
        FailureReason = failureReason;
        Measurements = measurements;
    }

    public static GetSensorAirQualityMeasurementsResult Success(
        IReadOnlyList<AirQualityMeasurement> measurements) =>
        new(TelemetryQueryOutcome.Succeeded, null, measurements);

    public static GetSensorAirQualityMeasurementsResult Failure(
        TelemetryQueryFailureReason reason) =>
        new(TelemetryQueryOutcome.Failed, reason, Array.Empty<AirQualityMeasurement>());
}
