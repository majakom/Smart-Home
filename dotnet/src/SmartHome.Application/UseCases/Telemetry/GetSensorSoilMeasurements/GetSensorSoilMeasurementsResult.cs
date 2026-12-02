using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Domain.Measurements;

namespace SmartHome.Application.UseCases.Telemetry.GetSensorSoilMeasurements;

public sealed record GetSensorSoilMeasurementsResult
{
   public TelemetryQueryOutcome Outcome { get; }
   public TelemetryQueryFailureReason? FailureReason { get; }
   public IReadOnlyList<SoilMeasurement> Measurements { get; }

   private GetSensorSoilMeasurementsResult(
       TelemetryQueryOutcome outcome,
       TelemetryQueryFailureReason? failureReason,
       IReadOnlyList<SoilMeasurement> measurements)
   {
       Outcome = outcome;
       FailureReason = failureReason;
       Measurements = measurements;
   }

    public static GetSensorSoilMeasurementsResult Success(
       IReadOnlyList<SoilMeasurement> measurements) =>
       new(TelemetryQueryOutcome.Succeeded, null, measurements);

    public static GetSensorSoilMeasurementsResult Failure(
        TelemetryQueryFailureReason reason) =>
        new(TelemetryQueryOutcome.Failed, reason, Array.Empty<SoilMeasurement>());
}
