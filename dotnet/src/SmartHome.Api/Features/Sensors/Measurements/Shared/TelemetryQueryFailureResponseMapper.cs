using SmartHome.Application.UseCases.Telemetry.Shared.Results;

namespace SmartHome.Api.Features.Sensors.Measurements.Shared;

public static class TelemetryQueryFailureResponseMapper
{
    public static IResult MapFailure(TelemetryQueryFailureReason reason)
    {
        return reason switch
        {
            TelemetryQueryFailureReason.SensorNotFound =>
                Results.NotFound(),

            TelemetryQueryFailureReason.InvalidSensorCategory =>
                CreateValidationError(
                    "sensorId",
                    "The sensor category does not match the requested measurement type."
                ),

            TelemetryQueryFailureReason.InvalidSensorId =>
                CreateValidationError(
                    "sensorId",
                    "The sensor ID is invalid."
                ),

            TelemetryQueryFailureReason.InvalidFromUtc =>
                CreateValidationError(
                    "fromUtc",
                    "The start time must be a valid UTC timestamp."
                ),

            TelemetryQueryFailureReason.InvalidToUtc =>
                CreateValidationError(
                    "toUtc",
                    "The end time must be a valid UTC timestamp."
                ),

            TelemetryQueryFailureReason.InvalidTimeRange =>
                CreateValidationError(
                    "fromUtc",
                    "The start time must not be later than the end time."
                ),

            TelemetryQueryFailureReason.InvalidLimit =>
                CreateValidationError(
                    "limit",
                    "The limit must be between 1 and 500."
                ),

            _ => Results.Problem(
                "An unexpected measurement query failure occurred."
            )
        };
    }

    public static IResult CreateValidationError(string key, string message)
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                [key] = [message]
            }
        );
    }
}
