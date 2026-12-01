namespace SmartHome.Api.Features.Sensors.Measurements.AirQuality;

public static class AirQualityEndpoints
{
    public static IEndpointRouteBuilder MapAirQualityEndpoints(
        this IEndpointRouteBuilder endpoints
    )
    {
        var group = endpoints
            .MapGroup("/{sensorId}/measurements/air-quality")
            .WithTags("Sensor air quality measurements");

        group.MapGet("/", GetSensorAirQualityMeasurements.GetSensorAirQualityMeasurementsEndpoint.Handle)
            .WithName("GetSensorAirQualityMeasurements")
            .WithSummary("Gets air quality measurements for a sensor within a time range")
            .Produces<IReadOnlyList<AirQualityMeasurementResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return endpoints;
    }
}
