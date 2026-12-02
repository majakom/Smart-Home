using SmartHome.Application.UseCases.Telemetry.Shared;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Domain.Measurements;

namespace SmartHome.Application.UseCases.Telemetry.RecordLightMeasurement;

public sealed record RecordLightMeasurementResult
{
    public TelemetryOutcome Outcome { get; }
    public TelemetryRejectionReason? RejectionReason { get; }
    public LightMeasurementId? MeasurementId { get; }

    private RecordLightMeasurementResult(
        TelemetryOutcome outcome,
        TelemetryRejectionReason? rejectionReason,
        LightMeasurementId? measurementId)
    {
        Outcome = outcome;
        RejectionReason = rejectionReason;
        MeasurementId = measurementId;
    }

    public static RecordLightMeasurementResult Recorded(
        LightMeasurementId measurementId) =>
        new(TelemetryOutcome.Recorded, null, measurementId);

    public static RecordLightMeasurementResult Duplicate() =>
        new(TelemetryOutcome.Duplicate, null, null);

    public static RecordLightMeasurementResult Rejected(
        TelemetryRejectionReason reason) =>
        new(TelemetryOutcome.Rejected, reason, null);
}
