using SmartHome.Application.UseCases.Telemetry.GetSensorClimateMeasurements;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Api.Features.Sensors.Measurements.Shared;
using SmartHome.Domain.Sensors;

namespace SmartHome.Api.Features.Sensors.Measurements.Climate.GetSensorClimateMeasurements;

public static class GetSensorClimateMeasurementsEndpoint
{
    public static async Task<IResult> Handle(
        string sensorId,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        GetSensorClimateMeasurementsUseCase getSensorClimateMeasurementsUseCase,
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

        GetSensorClimateMeasurementsRequest request = new(
            new SensorId(parsedSensorId),
            fromUtc.UtcDateTime,
            toUtc.UtcDateTime,
            limit
        );

        GetSensorClimateMeasurementsResult result = 
            await getSensorClimateMeasurementsUseCase.ExecuteAsync(
                request,
                cancellationToken
            );

        if (result.Outcome == TelemetryQueryOutcome.Failed)
        {
            if (result.FailureReason is not TelemetryQueryFailureReason reason)
                return Results.Problem("The measurement query failed.");

            return TelemetryQueryFailureResponseMapper.MapFailure(reason);
        }

        IReadOnlyList<ClimateMeasurementResponse> response = result.Measurements
            .Select(ClimateMeasurementResponseMapper.Map)
            .ToList();

        return Results.Ok(response);
    }

}
