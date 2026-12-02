using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Domain.Measurements;

namespace SmartHome.Application.UseCases.Telemetry.GetSensorLightMeasurements;

public sealed record GetSensorLightMeasurementsResult
{
   public TelemetryQueryOutcome Outcome { get; }
   public TelemetryQueryFailureReason? FailureReason { get; }
   public IReadOnlyList<LightMeasurement> Measurements { get; }

   private GetSensorLightMeasurementsResult(
       TelemetryQueryOutcome outcome,
       TelemetryQueryFailureReason? failureReason,
       IReadOnlyList<LightMeasurement> measurements)
   {
       Outcome = outcome;
       FailureReason = failureReason;
       Measurements = measurements;
   }

    public static GetSensorLightMeasurementsResult Success(
       IReadOnlyList<LightMeasurement> measurements) =>
       new(TelemetryQueryOutcome.Succeeded, null, measurements);

    public static GetSensorLightMeasurementsResult Failure(
        TelemetryQueryFailureReason reason) =>
        new(TelemetryQueryOutcome.Failed, reason, Array.Empty<LightMeasurement>());
}
