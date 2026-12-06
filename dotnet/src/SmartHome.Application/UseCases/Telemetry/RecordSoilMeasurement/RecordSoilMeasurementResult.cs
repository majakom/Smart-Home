using SmartHome.Application.UseCases.Telemetry.Shared;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Domain.Measurements;

namespace SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;

public sealed record RecordSoilMeasurementResult
{
    public TelemetryOutcome Outcome { get; }
    public TelemetryRejectionReason? RejectionReason { get; }
    public SoilMeasurementId? MeasurementId { get; }

    private RecordSoilMeasurementResult(
        TelemetryOutcome outcome,
        TelemetryRejectionReason? rejectionReason,
        SoilMeasurementId? measurementId)
    {
        Outcome = outcome;
        RejectionReason = rejectionReason;
        MeasurementId = measurementId;
    }

    public static RecordSoilMeasurementResult Recorded(
        SoilMeasurementId measurementId) =>
        new(TelemetryOutcome.Recorded, null, measurementId);

    public static RecordSoilMeasurementResult Duplicate() =>
        new(TelemetryOutcome.Duplicate, null, null);

    public static RecordSoilMeasurementResult Rejected(
        TelemetryRejectionReason reason) =>
        new(TelemetryOutcome.Rejected, reason, null);
}