using SmartHome.Application.UseCases.Telemetry.GetSensorAirQualityMeasurements;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Api.Features.Sensors.Measurements.Shared;
using SmartHome.Domain.Sensors;

namespace SmartHome.Api.Features.Sensors.Measurements.AirQuality.GetSensorAirQualityMeasurements;

public static class GetSensorAirQualityMeasurementsEndpoint
{
    public static async Task<IResult> Handle(
        string sensorId,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        GetSensorAirQualityMeasurementsUseCase getSensorAirQualityMeasurementsUseCase,
        CancellationToken cancellationToken,
        int limit = 100
    )
    {
        if (!Guid.TryParse(sensorId, out Guid parsedSensorId))
        {
            return TelemetryQueryFailureResponseMapper.CreateValidationError(
                "sensorId",
                "The sensor ID must be a valid GUID."
            );
        }

        GetSensorAirQualityMeasurementsRequest request = new(
            new SensorId(parsedSensorId),
            fromUtc.UtcDateTime,
            toUtc.UtcDateTime,
            limit
        );

        GetSensorAirQualityMeasurementsResult result = 
            await getSensorAirQualityMeasurementsUseCase.ExecuteAsync(
                request,
                cancellationToken
            );

        if (result.Outcome == TelemetryQueryOutcome.Failed)
        {
            if (result.FailureReason is not TelemetryQueryFailureReason reason)
                return Results.Problem("The measurement query failed.");

            return TelemetryQueryFailureResponseMapper.MapFailure(reason);
        }

        IReadOnlyList<AirQualityMeasurementResponse> response = result.Measurements
            .Select(AirQualityMeasurementResponseMapper.Map)
            .ToList();

        return Results.Ok(response);
    }

}
