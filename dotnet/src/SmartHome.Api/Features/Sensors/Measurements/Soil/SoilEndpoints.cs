namespace SmartHome.Api.Features.Sensors.Measurements.Soil;

public static class SoilEndpoints
{
    public static IEndpointRouteBuilder MapSoilEndpoints(
        this IEndpointRouteBuilder endpoints
    )
    {
        var group = endpoints
            .MapGroup("/{sensorId}/measurements/soil")
            .WithTags("Sensor soil measurements");

        group.MapGet("/", GetSensorSoilMeasurements.GetSensorSoilMeasurementsEndpoint.Handle)
            .WithName("GetSensorSoilMeasurements")
            .WithSummary("Gets soil measurements for a sensor within a time range")
            .Produces<IReadOnlyList<SoilMeasurementResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return endpoints;
    }
}
