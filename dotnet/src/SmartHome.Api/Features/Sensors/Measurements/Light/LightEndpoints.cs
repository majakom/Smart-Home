namespace SmartHome.Api.Features.Sensors.Measurements.Light;

public static class LightEndpoints
{
    public static IEndpointRouteBuilder MapLightEndpoints(
        this IEndpointRouteBuilder endpoints
    )
    {
        var group = endpoints
            .MapGroup("/{sensorId}/measurements/light")
            .WithTags("Sensor light measurements");

        group.MapGet("/", GetSensorLightMeasurements.GetSensorLightMeasurementsEndpoint.Handle)
            .WithName("GetSensorLightMeasurements")
            .WithSummary("Gets light measurements for a sensor within a time range")
            .Produces<IReadOnlyList<LightMeasurementResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return endpoints;
    }
}
