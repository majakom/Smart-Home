using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Infrastructure.Persistence.Configurations;

public sealed class LightMeasurementConfiguration : IEntityTypeConfiguration<LightMeasurement>
{
    public void Configure(EntityTypeBuilder<LightMeasurement> builder)
    {
        builder.ToTable("light_measurements");

        builder.HasKey(measurement => measurement.Id);

        builder.Property(measurement => measurement.Id)
            .HasConversion(id => id.Value, value => new LightMeasurementId(value))
            .ValueGeneratedNever();

        builder.Property(measurement => measurement.SourceMessageId)
            .HasConversion(id => id.Value, value => new SourceMessageId(value))
            .IsRequired();

        builder.Property(measurement => measurement.SensorId)
            .HasConversion(id => id.Value, value => new SensorId(value))
            .IsRequired();

        builder.HasOne<Sensor>()
            .WithMany()
            .HasForeignKey(measurement => measurement.SensorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(measurement => measurement.MeasuredAtUtc)
            .IsRequired();

        builder.Property(measurement => measurement.ReceivedAtUtc)
            .IsRequired();

        builder.Property(measurement => measurement.IlluminanceLux)
            .HasPrecision(11, 5);

        builder.HasIndex(measurement => new
        {
            measurement.SensorId,
            measurement.MeasuredAtUtc
        });

        // Prevent replays of the same sensor message from creating duplicate measurements.
        builder.HasIndex(measurement => new
        {
            measurement.SensorId,
            measurement.SourceMessageId
        })
        .IsUnique()
        .HasDatabaseName(IndexNames.LightMeasurementSensorSourceMessage);
    }
}
