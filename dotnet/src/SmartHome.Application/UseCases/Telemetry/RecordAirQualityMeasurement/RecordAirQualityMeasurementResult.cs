using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Domain.Measurements;

namespace SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;

public sealed record RecordAirQualityMeasurementResult
{
    public TelemetryOutcome Outcome { get; }
    public TelemetryRejectionReason? RejectionReason { get; }
    public AirQualityMeasurementId? MeasurementId { get; }

    private RecordAirQualityMeasurementResult(
        TelemetryOutcome outcome,
        TelemetryRejectionReason? rejectionReason,
        AirQualityMeasurementId? measurementId)
    {
        Outcome = outcome;
        RejectionReason = rejectionReason;
        MeasurementId = measurementId;
    }

    public static RecordAirQualityMeasurementResult Recorded(
        AirQualityMeasurementId measurementId) =>
        new(TelemetryOutcome.Recorded, null, measurementId);

    public static RecordAirQualityMeasurementResult Duplicate() =>
        new(TelemetryOutcome.Duplicate, null, null);

    public static RecordAirQualityMeasurementResult Rejected(
        TelemetryRejectionReason reason) =>
        new(TelemetryOutcome.Rejected, reason, null);
}
