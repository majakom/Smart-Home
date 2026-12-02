namespace SmartHome.Domain.Measurements;

public readonly record struct SoilMeasurementId(Guid Value)
{
    public static SoilMeasurementId New() => new(Guid.NewGuid());

    public bool IsEmpty => Value == Guid.Empty;
}
