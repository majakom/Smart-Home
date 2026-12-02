using Microsoft.EntityFrameworkCore;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Infrastructure.Persistence.Adapters.Telemetry;

public class EfLightMeasurementReader : ILightMeasurementReader
{
    private readonly SmartHomeDbContext _dbContext;

    public EfLightMeasurementReader(SmartHomeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<LightMeasurement>> GetBySensorIdAsync(
        SensorId sensorId,
        DateTime fromUtc,
        DateTime toUtc,
        int limit,
        CancellationToken cancellationToken
    )
    {
        return await _dbContext.LightMeasurements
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
