using SmartHome.Application.UseCases.Telemetry.GetSensorLightMeasurements;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Api.Features.Sensors.Measurements.Shared;
using SmartHome.Domain.Sensors;

namespace SmartHome.Api.Features.Sensors.Measurements.Light.GetSensorLightMeasurements;

public static class GetSensorLightMeasurementsEndpoint
{
    public static async Task<IResult> Handle(
        string sensorId,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        GetSensorLightMeasurementsUseCase getSensorLightMeasurementsUseCase,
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

        GetSensorLightMeasurementsRequest request = new(
            new SensorId(parsedSensorId),
            fromUtc.UtcDateTime,
            toUtc.UtcDateTime,
            limit
        );

        GetSensorLightMeasurementsResult result =
            await getSensorLightMeasurementsUseCase.ExecuteAsync(
                request,
                cancellationToken
            );

        if (result.Outcome == TelemetryQueryOutcome.Failed)
        {
            if (result.FailureReason is not TelemetryQueryFailureReason reason)
                return Results.Problem("The measurement query failed.");

            return TelemetryQueryFailureResponseMapper.MapFailure(reason);
        }

        IReadOnlyList<LightMeasurementResponse> response = result.Measurements
            .Select(LightMeasurementResponseMapper.Map)
            .ToList();

        return Results.Ok(response);
    }
}
