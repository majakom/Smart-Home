using Microsoft.EntityFrameworkCore;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Infrastructure.Persistence.Adapters.Telemetry;

public class EfAirQualityMeasurementReader : IAirQualityMeasurementReader
{
    private readonly SmartHomeDbContext _dbContext;

    public EfAirQualityMeasurementReader(SmartHomeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<AirQualityMeasurement>> GetBySensorIdAsync(
        SensorId sensorId,
        DateTime fromUtc,
        DateTime toUtc,
        int limit,
        CancellationToken cancellationToken
    )
    {
        return await _dbContext.AirQualityMeasurements
            .AsNoTracking()
            .Where(measurement =>
                measurement.SensorId == sensorId &&
                measurement.MeasuredAtUtc >= fromUtc &&
                measurement.MeasuredAtUtc <= toUtc
            )
            .OrderByDescending(measurement => measurement.MeasuredAtUtc)
            .ThenByDescending(measurement => measurement.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }
}
