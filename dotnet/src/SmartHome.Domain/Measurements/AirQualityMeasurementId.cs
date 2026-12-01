namespace SmartHome.Domain.Measurements;

public readonly record struct AirQualityMeasurementId(Guid Value)
{
    public static AirQualityMeasurementId New() => new(Guid.NewGuid());

    public bool IsEmpty => Value == Guid.Empty;
}
