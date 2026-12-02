namespace SmartHome.Domain.Measurements;

public readonly record struct LightMeasurementId(Guid Value)
{
    public static LightMeasurementId New() => new(Guid.NewGuid());

    public bool IsEmpty => Value == Guid.Empty;
}
